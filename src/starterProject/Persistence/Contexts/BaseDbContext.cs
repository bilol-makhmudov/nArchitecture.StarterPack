using ArchForge.Core.Security.Helper;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;

namespace Persistence.Contexts;

public class BaseDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    protected IConfiguration Configuration { get; set; }
    public DbSet<AppPermission> AppPermissions { get; set; }
    public DbSet<AppSetting> AppSettings { get; set; }
    public DbSet<AppPermissionType> AppPermissionTypes { get; set; }
    public DbSet<EmailAuthenticator> EmailAuthenticators { get; set; }
    public DbSet<LoginGroupAppPermission> LoginGroupAppPermissions { get; set; }
    public DbSet<LoginGroup> LoginGroups { get; set; }
    public DbSet<OtpAuthenticator> OtpAuthenticators { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<ChangeLog> ChangeLogs { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<UserLogin> UserLogins { get; set; }
    public DbSet<UserLoginGroup> UserLoginGroups { get; set; }
    public DbSet<UserLoginState> UserLoginStates { get; set; }

    public BaseDbContext(DbContextOptions dbContextOptions, IConfiguration configuration) : base(dbContextOptions)
    {
        Configuration = configuration;
        _httpContextAccessor = this.GetService<IHttpContextAccessor>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override int SaveChanges()
    {
        OnBeforeSaveChanges();
        return base.SaveChanges();

    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        OnBeforeSaveChanges();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void OnBeforeSaveChanges()
    {
        var now = DateTime.UtcNow;
        var logList = new List<ChangeLog>();
        var notTrackedProperties = new List<string> { "ModifiedDate" };
        var notTrackedEntities = new List<string> { "AppPermission", "AppPermissionType", "AppSetting", "RefreshToken", "OtpAuthenticator", "EmailAuthenticator",};

        var editedEntityEntries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified && notTrackedEntities.Contains(e.Entity.GetType().UnderlyingSystemType.Name) == false)
            .ToList();

        var changeLogGroupId = Guid.NewGuid();

        foreach (var e in editedEntityEntries)
        {
            e.OriginalValues.SetValues(e.GetDatabaseValues()!);

            var primaryKeyProperty = e.Metadata.FindPrimaryKey()?.Properties.FirstOrDefault();
            string? primaryKeyValue = null;
            if (primaryKeyProperty != null)
            {
                primaryKeyValue = e.OriginalValues[primaryKeyProperty.Name]?.ToString();
            }

            foreach (var p in e.Properties)
            {
                if (notTrackedProperties.Contains(p.Metadata.Name) ||
                    !p.IsModified ||
                    p.Metadata.IsShadowProperty() ||
                    p.Metadata.IsConcurrencyToken)
                {
                    continue;
                }

                var oldValue = p.OriginalValue?.ToString();
                var newValue = p.CurrentValue?.ToString();

                if (Equals(oldValue, newValue))
                {
                    continue;
                }

                var entityName = e.Entity.GetType().Name;

                var jsonDto = new
                {
                    ChangeLogGroupId = changeLogGroupId,
                    PropertyName = p.Metadata.Name,
                    OldValue = oldValue,
                    NewValue = newValue,
                    PrimaryKeyValue = primaryKeyValue,
                    LocalIpAddress = getLocalIpAddress,
                    RemoteIpAddress = getRemoteIpAddress,
                    HostName = getHostName,
                    TransactionBy = GetCurrentUserId(),
                    TransactionDate = now,
                    UserIpAddress = GetUserIpAddressInternal(),
                };

                var jsonString = JsonSerializer.Serialize(jsonDto, new JsonSerializerOptions { WriteIndented = false });
                ChangeLog log = new ChangeLog()
                {
                    EntityName = entityName,
                    ChangeLogJson = jsonString,
                };

                logList.Add(log);
            }
        }

        if (logList.Any())
        {
            ChangeLogs.AddRange(logList);
        }
    }

    private long? GetCurrentUserId()
    {
        string? idClaim = _httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return long.TryParse(idClaim, out var parsed) ? parsed : (long?)null;
    }

    #region Network Infos

    private string? getLocalIpAddress => NetworkHelper.GetLocalIpAddress();

    private string getRemoteIpAddress => this._httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "";

    private string getHostName => NetworkHelper.GetHostName();

    private string GetUserIpAddressInternal()
    {
        var httpContext = _httpContextAccessor?.HttpContext;
        if (httpContext == null)
            return "Unknown/NoHttpContext";

        if (httpContext.Request.Headers.ContainsKey("X-Forwarded-For"))
            return httpContext.Request.Headers["X-Forwarded-For"].ToString();
        else
            return httpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "Unknown/NoIp";
    }

    #endregion
}
