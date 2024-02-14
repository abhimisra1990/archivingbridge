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

  public void CheckBeforeMigrate()
  {
    // do noting
  }
}

public partial class ExportBufferDbContext<TContext> : DbContext, IExportBufferDbContext where TContext : DbContext
{
  private readonly ExportBufferOptions _options;

  public DbSet<ExportBundle> ExportBundles { get; set; }

  /// <inheritdoc />
  public DbSet<ExportBufferItem> ExportBuffer { get; set; }

  public DbSet<ExportTransactionItem> ExportTransactions { get; set; } = null!;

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
                                                  .HasColumnName("IDENTIFIER");

                                            entity.Property(e => e.ConfigKey)
                                                  .HasColumnName("CONFIGKEY");

                                            entity.Property(e => e.ContentId)
                                                  .HasColumnName("CONTENTID")
                                                  .HasMaxLength(80);

                                            entity.Property(e => e.ContentData)
                                                  .HasColumnName("CONTENTDATA");

                                            entity.Property(e => e.ContentMetaInfo)
                                                  .HasColumnName("CONTENTMETAINFO");

                                            entity.Property(e => e.ContentType)
                                                  .HasColumnName("CONTENTTYPE")
                                                  .HasMaxLength(40);
                                            
                                            entity.Property(e => e.ContentHash)
                                                  .HasColumnName("CONTENTHASH")
                                                  .HasMaxLength(1024);

                                            entity.Property(e => e.ArchivingState)
                                                  .HasColumnName("ARCHIVINGSTATE");

                                            entity.Property(e => e.ArchivingDate)
                                                  .HasColumnName("ARCHIVINGDATE");

                                            entity.Property(e => e.LastChanged)
                                                  .HasColumnName("LASTCHANGED");

                                            entity.Property(e => e.RetryCount)
                                                  .HasColumnName("RETRYCOUNT");

                                            entity.Property(e => e.LastMessage)
                                                  .HasColumnName("LASTMESSAGE")
                                                  .HasMaxLength(1024);

                                            entity.Property(e => e.BundleId)
                                                  .HasColumnName("BUNDLEID");

                                            entity.Property(e => e.CustomData)
                                                  .HasColumnName("CUSTOMDATA")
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

                                        entity.Property(e => e.Identifier)
                                          .HasColumnName("IDENTIFIER");

                                        entity.Property(e => e.ConfigKey)
                                              .HasColumnName("CONFIGKEY");

                                        entity.Property(e => e.ProcState)
                                              .HasColumnName("PROCSTATE");

                                        entity.Property(e => e.LastChanged)
                                              .HasColumnName("LASTCHANGED");

                                        entity.Property(e => e.DateCreated)
                                              .HasColumnName("DATECREATED");

                                        entity.Property(e => e.CustomData)
                                              .HasColumnName("CUSTOMDATA")
                                              .HasMaxLength(1024);
                                      });

    modelBuilder.Entity<ExportTransactionItem>(entity =>
                                               {
                                                 entity.HasKey(e => e.ExportItemId);

                                                 entity.ToTable(_options.ExportTransactions.Name);

                                                 entity.Property(e => e.ExportItemId)
                                                       .HasColumnName("EXPORTITEMID")
                                                       .ValueGeneratedNever();

                                                 entity.Property(e => e.CreatedDate)
                                                       .HasColumnName("CREATEDDATE");

                                                 entity.Property(e => e.InstanceId)
                                                       .HasColumnName("INSTANCEID")
                                                       .HasMaxLength(80);

                                                 entity.HasOne(d => d.ExportItem)
                                                       .WithOne(p => p.ExportTrxItem)
                                                       .HasForeignKey<ExportTransactionItem>(d => d.ExportItemId)
                                                       .OnDelete(DeleteBehavior.Cascade)
                                                       .HasConstraintName("FK_ExportBufferTrx_ExportBuffer");

                                               });

    OnModelCreatingPartial(modelBuilder);

  }

  partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

  public void CheckBeforeMigrate()
  {
    // do nothing
  }
}
