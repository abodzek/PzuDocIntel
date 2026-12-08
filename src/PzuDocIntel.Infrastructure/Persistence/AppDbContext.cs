using Microsoft.EntityFrameworkCore;
using PzuDocIntel.Domain.Entities;

namespace PzuDocIntel.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<DocumentSchema> DocumentSchemas => Set<DocumentSchema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.ToTable("DocumentTypes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.ClassificationHints).HasMaxLength(4000);
        });

        modelBuilder.Entity<DocumentSchema>(entity =>
        {
            entity.ToTable("DocumentSchemas");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SchemaJson).IsRequired();
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.HasIndex(x => new { x.DocumentTypeId, x.Version }).IsUnique();
            entity.HasOne(x => x.DocumentType)
                .WithMany(x => x.Schemas)
                .HasForeignKey(x => x.DocumentTypeId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
