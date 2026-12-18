using ClubesDeportivos.Models;
using Microsoft.EntityFrameworkCore;

namespace ClubesDeportivos.Data;

public class ClubesContext(DbContextOptions<ClubesContext> options) : DbContext(options)
{
    public DbSet<Club> Clubes => Set<Club>();
    public DbSet<Miembro> Miembros => Set<Miembro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Miembro>()
            .HasOne(miembro => miembro.Club)
            .WithMany()
            .HasForeignKey(miembro => miembro.ClubId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
