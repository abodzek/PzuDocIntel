using Microsoft.EntityFrameworkCore;
using PzuDocIntel.Domain.Entities;

namespace PzuDocIntel.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<ProjectMembership> ProjectMemberships => Set<ProjectMembership>();
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<DocumentSchema> DocumentSchemas => Set<DocumentSchema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<ProjectMembership>(entity =>
        {
            entity.ToTable("ProjectMemberships");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Roles).HasConversion<int>();
            entity.HasIndex(x => new { x.ProjectId, x.UserId }).IsUnique();
            entity.HasOne(x => x.Project)
                .WithMany(x => x.Memberships)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.User)
                .WithMany(x => x.Memberships)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.ToTable("DocumentTypes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.ProjectId, x.Code }).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.ClassificationHints).HasMaxLength(4000);
            entity.HasOne(x => x.Project)
                .WithMany(x => x.DocumentTypes)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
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

            // At most one current schema per document type.
            entity.HasIndex(x => x.DocumentTypeId)
                .IsUnique()
                .HasFilter($"[{nameof(DocumentSchema.IsCurrent)}] = 1");
        });
    }
}
