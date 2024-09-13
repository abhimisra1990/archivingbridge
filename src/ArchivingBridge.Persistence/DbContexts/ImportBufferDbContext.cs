// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Options;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;

public class ImportBufferDbContext : ImportBufferDbContext<ImportBufferDbContext>
{
  /// <inheritdoc />
  public ImportBufferDbContext(DbContextOptions<ImportBufferDbContext> dbCtxOptions, ImportBufferOptions options) : base(dbCtxOptions, options) { }
}

public partial class ImportBufferDbContext<TContext> : DbContext, IImportBufferDbContext where TContext : DbContext
{
  private readonly ImportBufferOptions _options;

  /// <inheritdoc />
  public DbSet<ImportBufferItem> ImportBuffer { get; set; }

  /// <inheritdoc />
  public DbSet<ImportOrder> ImportOrders { get; set; }

  /// <summary>
  /// Initializes a new instance of type <see cref="ImportBufferDbContext{TContext}" />.
  /// </summary>
  /// <param name="dbCtxOptions">The database context options.</param>
  /// <param name="options">The options for export buffering.</param>
  /// <exception cref="ArgumentNullException">options</exception>
  public ImportBufferDbContext(DbContextOptions<TContext> dbCtxOptions, ImportBufferOptions options)
    : base(dbCtxOptions)
  {
    //var options = coreOptions;
    _options = options ?? throw new ArgumentNullException(nameof(options));
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<ImportBufferItem>(entity =>
    {
      entity.HasKey(e => e.Identifier);

      entity.ToTable(_options.ImportBufferData.Name);

      entity.Property(e => e.Identifier)
            .HasColumnName("IDENTIFIER")
            .ValueGeneratedNever();

      entity.Property(e => e.OrderId)
        .HasColumnName("ORDERID");

      entity.Property(e => e.ContentData)
        .HasColumnName("CONTENTDATA");

      entity.Property(e => e.ImportState)
        .HasColumnName("IMPORTSTATE");

      entity.Property(e => e.ImportDate)
        .HasColumnName("IMPORTDATE");

      entity.Property(e => e.ContentHash)
            .HasColumnName("CONTENTHASH")
            .HasMaxLength(1024);

      entity.Property(e => e.LastChanged)
            .HasColumnName("LASTCHANGED");

      entity.Property(e => e.LastMessage)
            .HasColumnName("LASTMESSAGE")
            .HasMaxLength(1024);

      entity.Property(e => e.RecordId)
            .HasColumnName("RECORDID")
            .HasMaxLength(80);

      entity.HasOne(d => d.Order)
            .WithMany(p => p.ImportBuffers)
            .HasForeignKey(d => d.OrderId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ImportBuffer_ImportOrders");
    });

    modelBuilder.Entity<ImportOrder>(entity =>
    {
      entity.HasKey(e => e.Identifier);


      entity.ToTable(_options.ImportOrders.Name);

      entity.Property(e => e.Identifier)
            .ValueGeneratedNever();

      entity.Property(e => e.ConfigKey)
            .HasColumnName("ConfigKey");

      entity.Property(e => e.LastChanged)
            .HasColumnName("LastChanged");
    });

    OnModelCreatingPartial(modelBuilder);
  }

  partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
