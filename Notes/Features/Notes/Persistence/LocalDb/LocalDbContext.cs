namespace Features.Notes.Persistence.LocalDb;

using Microsoft.EntityFrameworkCore;
using Features.Notes.Models.Local;

/// <summary>
/// Entity Framework Core DbContext for local SQLite database.
/// Handles local-first persistence of Notebooks and Notes with sync metadata.
/// </summary>
public class LocalDbContext : DbContext
{
    /// <summary>
    /// Notebooks table in local database
    /// </summary>
    public DbSet<NotebookLocal> Notebooks { get; set; } = null!;

    /// <summary>
    /// Notes table in local database
    /// </summary>
    public DbSet<NoteLocal> Notes { get; set; } = null!;

    public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ========== NOTEBOOK CONFIGURATION ==========
        var notebookBuilder = modelBuilder.Entity<NotebookLocal>();

        notebookBuilder.HasKey(n => n.Id);

        // Core properties
        notebookBuilder.Property(n => n.Id)
            .ValueGeneratedNever()
            .IsRequired();

        notebookBuilder.Property(n => n.IdEnte)
            .IsRequired();

        notebookBuilder.Property(n => n.Name)
            .IsRequired()
            .HasMaxLength(255);

        notebookBuilder.Property(n => n.Description)
            .HasMaxLength(1000);

        notebookBuilder.Property(n => n.Color)
            .HasMaxLength(7); // #RRGGBB format

        notebookBuilder.Property(n => n.Icon)
            .HasMaxLength(255);

        notebookBuilder.Property(n => n.Order)
            .HasDefaultValue(0);

        notebookBuilder.Property(n => n.IsDefault)
            .HasDefaultValue(false);

        notebookBuilder.Property(n => n.NoteCount)
            .HasDefaultValue(0);

        // Audit trail
        notebookBuilder.Property(n => n.CreatedById)
            .IsRequired();

        notebookBuilder.Property(n => n.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("datetime('now')");

        notebookBuilder.Property(n => n.ModifiedById);
        notebookBuilder.Property(n => n.ModifiedAt);
        notebookBuilder.Property(n => n.DeletedById);
        notebookBuilder.Property(n => n.DeletedAt);

        notebookBuilder.Property(n => n.IsDeleted)
            .HasDefaultValue(false);

        notebookBuilder.Property(n => n.Version)
            .HasDefaultValue(1)
            .IsConcurrencyToken();

        // Sync metadata
        notebookBuilder.Property(n => n.SyncState)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Created");

        notebookBuilder.Property(n => n.LastSyncedAt);
        notebookBuilder.Property(n => n.LastSyncFailedAt);
        notebookBuilder.Property(n => n.LastSyncError).HasMaxLength(1000);
        notebookBuilder.Property(n => n.SyncAttempts).HasDefaultValue(0);
        notebookBuilder.Property(n => n.RemoteVersion);
        notebookBuilder.Property(n => n.RemoteModifiedAt);
        notebookBuilder.Property(n => n.LocalChangeHash).HasMaxLength(256);
        notebookBuilder.Property(n => n.RemoteChangeHash).HasMaxLength(256);

        notebookBuilder.Property(n => n.IsDirty)
            .HasDefaultValue(true);

        notebookBuilder.Property(n => n.IsSyncing)
            .HasDefaultValue(false);

        notebookBuilder.Property(n => n.SyncMetadata);

        // Relationships
        notebookBuilder.HasMany(n => n.Notes)
            .WithOne()
            .HasForeignKey(n => n.NotebookId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for query performance
        notebookBuilder.HasIndex(n => n.IdEnte);
        notebookBuilder.HasIndex(n => n.CreatedById);
        notebookBuilder.HasIndex(n => n.IsDeleted);
        notebookBuilder.HasIndex(n => n.SyncState);
        notebookBuilder.HasIndex(n => n.IsDirty);
        notebookBuilder.HasIndex(new[] { nameof(NotebookLocal.IdEnte), nameof(NotebookLocal.IsDeleted) });

        // ========== NOTE CONFIGURATION ==========
        var noteBuilder = modelBuilder.Entity<NoteLocal>();

        noteBuilder.HasKey(n => n.Id);

        noteBuilder.Property(n => n.Id)
            .ValueGeneratedNever()
            .IsRequired();

        noteBuilder.Property(n => n.IdEnte)
            .IsRequired();

        noteBuilder.Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(500);

        noteBuilder.Property(n => n.Content)
            .IsRequired()
            .HasMaxLength(10000);

        noteBuilder.Property(n => n.NotebookId)
            .IsRequired();

        noteBuilder.Property(n => n.Category)
            .HasMaxLength(50);

        noteBuilder.Property(n => n.Priority)
            .HasMaxLength(50);

        noteBuilder.Property(n => n.Status)
            .HasMaxLength(50);

        // Tags stored as JSON (EF Core 7+) or comma-separated string
        noteBuilder.Property(n => n.Tags)
            .HasConversion(
                v => string.Join(",", v),
                v => v.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList())
            .HasMaxLength(1000);

        noteBuilder.Property(n => n.DueDate);
        noteBuilder.Property(n => n.IsPinned).HasDefaultValue(false);
        noteBuilder.Property(n => n.IsCompleted).HasDefaultValue(false);
        noteBuilder.Property(n => n.BackgroundColor).HasMaxLength(7);
        noteBuilder.Property(n => n.IsMarkdown).HasDefaultValue(false);

        // Audit trail
        noteBuilder.Property(n => n.CreatedById)
            .IsRequired();

        noteBuilder.Property(n => n.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("datetime('now')");

        noteBuilder.Property(n => n.ModifiedById);
        noteBuilder.Property(n => n.ModifiedAt);
        noteBuilder.Property(n => n.DeletedById);
        noteBuilder.Property(n => n.DeletedAt);

        noteBuilder.Property(n => n.IsDeleted)
            .HasDefaultValue(false);

        noteBuilder.Property(n => n.Version)
            .HasDefaultValue(1)
            .IsConcurrencyToken();

        // Sync metadata
        noteBuilder.Property(n => n.SyncState)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Created");

        noteBuilder.Property(n => n.LastSyncedAt);
        noteBuilder.Property(n => n.LastSyncFailedAt);
        noteBuilder.Property(n => n.LastSyncError).HasMaxLength(1000);
        noteBuilder.Property(n => n.SyncAttempts).HasDefaultValue(0);
        noteBuilder.Property(n => n.RemoteVersion);
        noteBuilder.Property(n => n.RemoteModifiedAt);
        noteBuilder.Property(n => n.LocalChangeHash).HasMaxLength(256);
        noteBuilder.Property(n => n.RemoteChangeHash).HasMaxLength(256);

        noteBuilder.Property(n => n.IsDirty)
            .HasDefaultValue(true);

        noteBuilder.Property(n => n.IsSyncing)
            .HasDefaultValue(false);

        noteBuilder.Property(n => n.SyncMetadata);

        // Indexes for query performance
        noteBuilder.HasIndex(n => n.IdEnte);
        noteBuilder.HasIndex(n => n.NotebookId);
        noteBuilder.HasIndex(n => n.CreatedById);
        noteBuilder.HasIndex(n => n.IsDeleted);
        noteBuilder.HasIndex(n => n.SyncState);
        noteBuilder.HasIndex(n => n.IsDirty);
        noteBuilder.HasIndex(n => n.IsPinned);
        noteBuilder.HasIndex(new[] { nameof(NoteLocal.IdEnte), nameof(NoteLocal.IsDeleted) });
        noteBuilder.HasIndex(new[] { nameof(NoteLocal.NotebookId), nameof(NoteLocal.IsDeleted) });
    }
}
