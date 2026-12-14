using Microsoft.EntityFrameworkCore;
using wkd_adventure.Models;

namespace wkd_adventure.Data;

public class wkd_adventureContext(DbContextOptions<wkd_adventureContext> options) : DbContext(options)
{
    public DbSet<wkd_adventure.Models.Booking> Booking { get; set; } = default!;
    public DbSet<wkd_adventure.Models.AdventureType> AdventureType { get; set; } = default!;
    public DbSet<wkd_adventure.Models.Admins> Admins { get; set; } = default!;

   

    // ensures admins table is created in the database with a unique constraint on the AccountName column
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Admins>()
            .HasIndex(a => a.AccountName)
            .IsUnique();
    }
}
