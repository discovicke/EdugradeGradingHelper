using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Backend.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Item> Items => Set<Item>();
    public DbSet<Checklist> Checklists => Set<Checklist>();
    public DbSet<ChecklistInstance> ChecklistInstances => Set<ChecklistInstance>();
    public DbSet<ChecklistItemInstance> ChecklistItemInstances => Set<ChecklistItemInstance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired();

            entity
                .HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Instance → Folder (Item)
        modelBuilder.Entity<ChecklistInstance>(entity =>
        {
            entity
                .HasOne(ci => ci.Folder)
                .WithMany()
                .HasForeignKey(ci => ci.FolderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Instance → ItemInstances (cascade)
        modelBuilder.Entity<ChecklistItemInstance>(entity =>
        {
            entity
                .HasOne(cii => cii.ChecklistInstance)
                .WithMany(ci => ci.ItemInstances)
                .HasForeignKey(cii => cii.ChecklistInstanceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
