using MaviAtlas.Models;
using Microsoft.EntityFrameworkCore;

namespace MaviAtlas.Data;

public class MaviAtlasContext : DbContext
{
    public MaviAtlasContext(DbContextOptions<MaviAtlasContext> options) : base(options) { }

    public DbSet<Tur> Turler { get; set; }
    public DbSet<Yorum> Yorumlar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Yorum>()
            .HasIndex(y => new { y.TurId, y.OlusturulmaUnixMilli });
    }
}