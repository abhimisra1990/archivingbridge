using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Bosch.Nexeed.ArchivingBridge.Persistence.Options;
using Microsoft.EntityFrameworkCore;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts
{
  public class ConfigSettingsDbContext : ConfigSettingsDbContext<ConfigSettingsDbContext>
  {
    public ConfigSettingsDbContext(DbContextOptions<ConfigSettingsDbContext> dbCtxOptions, ConfigSettingsOptions options) : base(dbCtxOptions, options) { }

    public void SetCheckBeforeAction(Action<ConfigSettingsDbContext> a)
    {
      base.SetCheckBeforeAction(t => a((ConfigSettingsDbContext) t));
    }
  }

  public partial class ConfigSettingsDbContext<TContext> : DbContext, IConfigSettingsDbContext where TContext : DbContext
  {
    private readonly ConfigSettingsOptions _options;

    private Action<ConfigSettingsDbContext<TContext>> _checkBeforeAction;

    public void CheckBeforeMigrate()
    {
      if (_checkBeforeAction != null)
      {
        _checkBeforeAction(this);
      }
    }

    public void SetCheckBeforeAction(Action<ConfigSettingsDbContext<TContext>> a)
    {
      _checkBeforeAction = a;
    }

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
                                           
                                           entity.Property(e => e.AdapterType)
                                             .HasColumnName("ADAPTERTYPE")
                                             .HasMaxLength(30);

                                           entity.Property(e => e.ConfigData)
                                             .HasColumnName("CONFIGDATA")
                                             .HasColumnType("text");

                                           entity.Property(e => e.LastChanged)
                                             .HasColumnName("LASTCHANGED");

                                           entity.Property(e => e.ModuleId)
                                              .HasColumnName("MODULEID")
                                              .HasMaxLength(80);

                                           entity.Property(e => e.TenantId)
                                             .HasColumnName("TENANTID");

                                           entity.Property(e => e.Identifier)
                                             .HasColumnName("IDENTIFIER");

                                           entity.HasIndex(e => new { e.TenantId, e.ModuleId }, "IX_ConfigSettings")
                                            .IsUnique();
                                         });

      OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

  }
}
