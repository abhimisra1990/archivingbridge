// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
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
  private ExportBufferOptions _options;
  /// <inheritdoc />
  public DbSet<ExportBufferItem> ExportBuffer { get; set; }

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

                                        entity.Property(e => e.ContentMetaInfo)
                                              .HasColumnType("text");

                                        entity.Property(e => e.ContentHash)
                                              .HasMaxLength(1024);

                                        entity.Property(e => e.LastChanged)
                                              .HasDefaultValueSql("(getdate())");

                                        entity.Property(e => e.LastMessage)
                                              .HasMaxLength(1024);
                                      });
    OnModelCreatingPartial(modelBuilder);
  }

  partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

}
