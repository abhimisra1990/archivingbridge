// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Options;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;

public class ExportBufferDbContext : ExportBufferDbContext<ExportBufferDbContext>
{
  /// <inheritdoc />
  public ExportBufferDbContext(DbContextOptions<ExportBufferDbContext> dbCtxOptions, ExportBufferOptions options) : base(dbCtxOptions, options) { }
}

public partial class ExportBufferDbContext<TContext> : DbContext, IExportBufferDbContext where TContext : DbContext
{
  private readonly ExportBufferOptions _options;

  public DbSet<ExportBundle> ExportBundles { get; set; }

  /// <inheritdoc />
  public DbSet<ExportBufferItem> ExportBuffer { get; set; }

  public DbSet<ExportTransactionItem> ExportTransactions{ get; set; } = null!;

  /// <summary>
  /// Initializes a new instance of type <see cref="ExportBufferDbContext{TContext}" />.
  /// </summary>
  /// <param name="dbCtxOptions">The database context options.</param>
  /// <param name="options">The options for export buffering.</param>
  /// <exception cref="ArgumentNullException">options</exception>
  public ExportBufferDbContext(DbContextOptions<TContext> dbCtxOptions, ExportBufferOptions options)
    : base(dbCtxOptions)
  {
    //var options = coreOptions;
    _options = options ?? throw new ArgumentNullException(nameof(options));
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<ExportBufferItem>(entity =>
                                          {
                                            entity.HasKey(e => e.Identifier);

                                            entity.ToTable(_options.ExportBufferData.Name);

                                            entity.Property(e => e.Identifier)
                                                  .HasColumnName("Identifier")
                                                  .HasDefaultValueSql("(newid())");

                                            entity.Property(e => e.ConfigKey)
                                                  .HasColumnName("ConfigKey");

                                            entity.Property(e => e.ContentData)
                                                  .HasColumnName("ContentData");

                                            entity.Property(e => e.ContentId)
                                                  .HasMaxLength(80);

                                            entity.Property(e => e.ContentType)
                                                  .HasMaxLength(40);

                                            entity.Property(e => e.ContentMetaInfo)
                                                  .HasColumnType("text");

                                            entity.Property(e => e.ContentHash)
                                                  .HasMaxLength(1024);

                                            entity.Property(e => e.LastChanged)
                                                  .HasDefaultValueSql("(getdate())");

                                            entity.Property(e => e.LastMessage)
                                                  .HasMaxLength(1024);

                                            entity.Property(e => e.BundleId)
                                                  .HasColumnName("BundleId");

                                            entity.Property(e => e.CustomData)
                                                  .HasMaxLength(1024);

                                            entity.HasOne(d => d.Bundle)
                                                  .WithMany(p => p.BufferItems)
                                                  .HasForeignKey(d => d.BundleId)
                                                  .OnDelete(DeleteBehavior.ClientSetNull)
                                                  .HasConstraintName("FK_ExportBuffer_Bundles");

                                          });

    modelBuilder.Entity<ExportBundle>(entity =>
                                               {
                                                 entity.HasKey(e => e.Identifier);

                                                 entity.ToTable(_options.ExportBundles.Name);

                                                 entity.Property(e => e.LastChanged)
                                                       .HasDefaultValueSql("(getdate())");

                                                 entity.Property(e => e.CustomData)
                                                       .HasMaxLength(1024);

                                                 entity.Property(e => e.DateCreated)
                                                       .HasDefaultValueSql("(getdate())");

                                               });

    modelBuilder.Entity<ExportTransactionItem>(entity =>
                                               {
                                                 entity.HasKey(e => e.ExportItemId);

                                                 entity.ToTable(_options.ExportTransactions.Name);

                                                 entity.Property(e => e.ExportItemId)
                                                       .ValueGeneratedNever();

                                                 entity.Property(e => e.CreatedDate)
                                                       .HasDefaultValueSql("(getdate())");

                                                 entity.Property(e => e.InstanceId)
                                                       .HasMaxLength(80);

                                                 entity.HasOne(d => d.ExportItem)
                                                       .WithOne(p => p.ExportTrxItem)
                                                       .HasForeignKey<ExportTransactionItem>(d => d.ExportItemId)
                                                       .OnDelete(DeleteBehavior.ClientSetNull)
                                                       .HasConstraintName("FK_ExportBufferTrx_ExportBuffer");
                                                 
                                               });

                                                 OnModelCreatingPartial(modelBuilder);

                                               }

                                               partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

}
