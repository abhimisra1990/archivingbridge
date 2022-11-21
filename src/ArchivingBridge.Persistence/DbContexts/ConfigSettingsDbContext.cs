using Bosch.Nexeed.ArchivingBridge.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Options;
using Microsoft.EntityFrameworkCore;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts
{
  public class ConfigSettingsDbContext : ConfigSettingsDbContext<ConfigSettingsDbContext>
  {
    public ConfigSettingsDbContext(DbContextOptions<ConfigSettingsDbContext> dbCtxOptions, ConfigSettingsOptions options) : base(dbCtxOptions, options) { }
  }

  public partial class ConfigSettingsDbContext<TContext> : DbContext, IConfigSettingsDbContext where TContext : DbContext
  {
    private readonly ConfigSettingsOptions _options;

    public virtual DbSet<ConfigSetting> ConfigSettings { get; set; } = null!;

    /// <summary>
    /// Initializes a new instance of type <see cref="ConfigSettingsDbContext" />.
    /// </summary>
    /// <param name="dbCtxOptions">The dbCtxOptions.</param>
    /// <param name="options">The "config settings" dbCtxOptions.</param>
    /// <exception cref="ArgumentNullException">options</exception>
    public ConfigSettingsDbContext(DbContextOptions<TContext> dbCtxOptions, ConfigSettingsOptions options)
      : base(dbCtxOptions)
    {
      _options = options ?? throw new ArgumentNullException(nameof(options));
    }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      if (!string.IsNullOrWhiteSpace(_options.DefaultSchema))
        modelBuilder.HasDefaultSchema(_options.DefaultSchema);

      modelBuilder.Entity<ConfigSetting>(entity =>
                                         {
                                           entity.HasKey(e => e.Identifier);

                                           entity.ToTable(_options.ConfigSetting.Name);

                                           entity.Property(e => e.Identifier)
                                            .HasColumnName("Identifier")
                                            .HasDefaultValueSql("(newid())");

                                           entity.Property(e => e.AdapterType)
                                            .HasMaxLength(30);

                                           entity.Property(e => e.ConfigData)
                                            .HasColumnType("text");

                                           entity.Property(e => e.LastChanged)
                                            .HasDefaultValueSql("(getdate())");

                                           entity.Property(e => e.ModuleId)
                                            .HasMaxLength(80);

                                           entity.HasIndex(e => new { e.TenantId, e.ModuleId }, "IX_ConfigSettings")
                                            .IsUnique();
                                         });

      OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
  }
}
