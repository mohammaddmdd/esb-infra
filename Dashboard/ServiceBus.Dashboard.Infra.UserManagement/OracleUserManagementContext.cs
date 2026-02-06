using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.Dashboard.Core.Business.Entities;

namespace ServiceBus.Dashboard.Infra.UserManagement;
public class OracleUserManagementContext : BaseUserManagementContext
{
    private readonly string _connectionstring;
    private readonly ILoggerFactory _loggerFactory;
    private static int _commandTimeout;

    /// <summary>
    /// This constructor is dedicated only to migrations
    /// </summary>
    public OracleUserManagementContext(string connectionstring, int commandTimeout = 60) : base()
    {
        _connectionstring = connectionstring;
        _commandTimeout = commandTimeout;
    }

    public OracleUserManagementContext(UserManagementDbOptions configuration, ICurrentUserId currentUserId, string connectionstring, ILoggerFactory loggerFactory, int commandTimeout = 60)
        : base(configuration, currentUserId)
    {
        _connectionstring = connectionstring;
        _loggerFactory = loggerFactory;
        _commandTimeout = commandTimeout;
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
            .UseOracle(_connectionstring,
                                options =>
                                {
                                    options.CommandTimeout(_commandTimeout);
                                    options.MigrationsHistoryTable("A0DASHBOARDMIGRATIONSHISTORY", "DBO");
                                    options.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19);
                                }
             // x => x.MigrationsHistoryTable("A0DASHBOARDMIGRATIONSHISTORY", "DBO")
             ).UseUpperCaseNamingConvention()
            /*.UseLoggerFactory(_loggerFactory)*/;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("DBO");
        modelBuilder.Entity<User>(b =>
        {
            b.HasMany(e => e.UserRoles)
                .WithOne(e => e.User)
                .HasForeignKey(ur => ur.UserId)
                .IsRequired();

        });
        modelBuilder.Entity<User>().Property(s => s.ConcurrencyStamp).HasColumnType("VARCHAR2").HasMaxLength(2000);
        modelBuilder.Entity<User>().Property(s => s.PasswordHash).HasColumnType("NCLOB");
        modelBuilder.Entity<User>().Property(s => s.SecurityStamp).HasColumnType("NCLOB");
        modelBuilder.Entity<User>().Property(s => s.PhoneNumber).HasColumnType("NCLOB");
        modelBuilder.Entity<User>().Property(p => p.JoinDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();


        modelBuilder.Entity<IdentityUserClaim<int>>().Property(s => s.ClaimValue).HasColumnType("VARCHAR2").HasMaxLength(2000);
        modelBuilder.Entity<IdentityUserClaim<int>>().Property(s => s.ClaimType).HasColumnType("VARCHAR2").HasMaxLength(2000);


        modelBuilder.Entity<Role>(b =>
        {
            b.HasMany(e => e.UserRoles)
                .WithOne(e => e.Role)
                .HasForeignKey(ur => ur.RoleId)
                .IsRequired();
        });
        modelBuilder.Entity<Role>().Property(s => s.ConcurrencyStamp).HasColumnType("VARCHAR2").HasMaxLength(2000);
        modelBuilder.Entity<Role>().Property(s => s.Access).HasColumnType("NCLOB");
        modelBuilder.Entity<Role>().Property(s => s.Description).HasColumnType("NCLOB");

        modelBuilder.Entity<IdentityRoleClaim<int>>().Property(s => s.ClaimValue).HasColumnType("VARCHAR2").HasMaxLength(2000);
        modelBuilder.Entity<IdentityRoleClaim<int>>().Property(s => s.ClaimType).HasColumnType("VARCHAR2").HasMaxLength(2000);


        modelBuilder.Entity<IdentityUserLogin<int>>().Property(s => s.ProviderDisplayName).HasColumnType("NCLOB");

        modelBuilder.Entity<IdentityUserToken<int>>().Property(s => s.Value).HasColumnType("NCLOB");


        modelBuilder.Entity<User>().ToTable("ASPNETUSERS");
        modelBuilder.Entity<Role>().ToTable("ASPNETROLES");
        modelBuilder.Entity<UserRole>().ToTable("ASPNETUSERROLES");
        modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("ASPNETUSERCLAIMS");
        modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("ASPNETROLECLAIMS");
        modelBuilder.Entity<IdentityUserToken<int>>().ToTable("ASPNETUSERTOKENS");
        modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("ASPNETUSERLOGINS");
    }
}
