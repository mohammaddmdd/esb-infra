using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using ServiceBus.Dashboard.Core.Business.Entities;

namespace ServiceBus.Dashboard.Infra.UserManagement
{
    public class UserManagementContext : BaseUserManagementContext
    {
        private readonly string _connectionstring;

        /// <summary>
        /// This constructor is dedicated only to migrations
        /// </summary>
        public UserManagementContext(string connectionstring) : base()
        {
            _connectionstring = connectionstring;
        }

        public UserManagementContext(UserManagementDbOptions configuration, ICurrentUserId currentUserId, string conncetionString)
            :base(configuration, currentUserId)
        {
            _connectionstring = conncetionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
                .UseSqlServer(_connectionstring,
                x => x.MigrationsHistoryTable("A0DashboardMigrationsHistory", "dbo"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(b =>
            {
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.User)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();
            });
            modelBuilder.Entity<User>().Property(s => s.ConcurrencyStamp).HasMaxLength(3999);

            modelBuilder.Entity<Role>(b =>
            {
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.Role)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();
            });
            modelBuilder.Entity<Role>().Property(s => s.ConcurrencyStamp).HasMaxLength(3999);

        }
    }
}

