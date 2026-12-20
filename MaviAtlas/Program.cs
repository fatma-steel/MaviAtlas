using Microsoft.EntityFrameworkCore;
using MaviAtlas.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MaviAtlasContext>
    (options => options.UseSqlite("Data Source=maviatlas.db"));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MaviAtlasContext>();
    db.Database.EnsureCreated();
    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS Yorumlar (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            TurId INTEGER NOT NULL,
            KullaniciUuid TEXT NOT NULL DEFAULT '',
            KullaniciAdi TEXT NOT NULL,
            Icerik TEXT NOT NULL,
            OlusturulmaUnixMilli INTEGER NOT NULL,
            FOREIGN KEY (TurId) REFERENCES Turler(Id) ON DELETE CASCADE
        );
        CREATE INDEX IF NOT EXISTS IX_Yorumlar_TurId_OlusturulmaUnixMilli 
        ON Yorumlar (TurId, OlusturulmaUnixMilli);
    ");
    
    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS Yorumlar (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            TurId INTEGER NOT NULL,
            KullaniciUuid TEXT NOT NULL DEFAULT '',
            KullaniciAdi TEXT NOT NULL,
            Icerik TEXT NOT NULL,
            OlusturulmaUnixMilli INTEGER NOT NULL,
            FOREIGN KEY (TurId) REFERENCES Turler(Id) ON DELETE CASCADE
        );
        CREATE INDEX IF NOT EXISTS IX_Yorumlar_TurId_OlusturulmaUnixMilli 
        ON Yorumlar (TurId, OlusturulmaUnixMilli);

        CREATE TABLE IF NOT EXISTS Duyurular (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            DuyuruTuru TEXT NOT NULL,
            Baslik TEXT NOT NULL,
            Icerik TEXT NOT NULL,
            OlusturulmaUnixMilli INTEGER NOT NULL
        );
        CREATE INDEX IF NOT EXISTS IX_Duyurular_OlusturulmaUnixMilli
        ON Duyurular (OlusturulmaUnixMilli);
    ");

    TurSeed.Tohumla(db);

    DuyuruSeed.Tohumla(db);

    try
    {
        db.Database.ExecuteSqlRaw("ALTER TABLE Yorumlar ADD COLUMN KullaniciUuid TEXT NOT NULL DEFAULT '';");
    }
    catch
    {
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.Use(async (context, next) =>
{
    const string cookieName = "MaviAtlasUserId";
    if (!context.Request.Cookies.TryGetValue(cookieName, out var userId) || string.IsNullOrWhiteSpace(userId))
    {
        userId = Guid.NewGuid().ToString();
        context.Response.Cookies.Append(cookieName, userId, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = true,
            IsEssential = true
        });
    }
    context.Items[cookieName] = userId;
    await next();
});

app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();