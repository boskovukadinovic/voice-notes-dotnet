using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using voice_notes_dotnet.Entities;

namespace voice_notes_dotnet.Data;

public class VoiceNotesDbContext : DbContext
{
    public VoiceNotesDbContext(DbContextOptions<VoiceNotesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Recording> Recordings => Set<Recording>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recording>(entity =>
        {
            entity.ToTable("recordings");
            entity.HasKey(recording => recording.Id);

            entity.Property(recording => recording.Id).HasColumnName("id");
            entity.Property(recording => recording.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            entity.Property(recording => recording.OriginalFilename).HasColumnName("original_filename").HasMaxLength(255);
            entity.Property(recording => recording.StoredPath).HasColumnName("stored_path").HasMaxLength(500);
            entity.Property(recording => recording.ContentType).HasColumnName("content_type").HasMaxLength(100);
            entity.Property(recording => recording.Status)
                .HasColumnName("status")
                .HasMaxLength(32)
                .HasConversion<string>()
                .IsRequired();

            ConfigureSystemInfo(entity);
            entity.HasQueryFilter(recording => !recording.IsDeleted);
        });
    }

    private static void ConfigureSystemInfo<TEntity>(EntityTypeBuilder<TEntity> entity)
        where TEntity : SystemInfo
    {
        entity.Property(item => item.CreatedAt).HasColumnName("created_at").IsRequired();
        entity.Property(item => item.CreatedBy).HasColumnName("created_by").HasMaxLength(100);
        entity.Property(item => item.UpdatedAt).HasColumnName("updated_at").IsRequired();
        entity.Property(item => item.UpdatedBy).HasColumnName("updated_by").HasMaxLength(100);
        entity.Property(item => item.IsDeleted).HasColumnName("is_deleted").IsRequired();
        entity.Property(item => item.DeletedBy).HasColumnName("deleted_by").HasMaxLength(100);
        entity.Property(item => item.DeletedAt).HasColumnName("deleted_at");
    }
}
