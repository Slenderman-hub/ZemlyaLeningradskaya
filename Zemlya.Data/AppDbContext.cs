using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Zemlya.Data.Models;

namespace Zemlya.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<HeritageObject> HeritageObjects => Set<HeritageObject>();
    public DbSet<Block> Blocks => Set<Block>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Proposal> Proposals => Set<Proposal>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<HeritageObject>().HasIndex(h => h.Number).IsUnique();
        builder.Entity<HeritageObject>().HasIndex(h => h.Slug).IsUnique();

        builder.Entity<HeritageObject>().Property(h => h.Status).HasConversion<string>();
        builder.Entity<Proposal>().Property(p => p.Status).HasConversion<string>();
    }
}