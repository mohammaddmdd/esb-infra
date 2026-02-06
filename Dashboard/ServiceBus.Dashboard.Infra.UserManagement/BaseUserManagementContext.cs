using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Dashboard.Core.Business.Entities;

namespace ServiceBus.Dashboard.Infra.UserManagement
{
	public abstract class BaseUserManagementContext : IdentityDbContext<
       User, Role, int,
       IdentityUserClaim<int>, UserRole, IdentityUserLogin<int>,
       IdentityRoleClaim<int>, IdentityUserToken<int>>
    {
        private readonly UserManagementDbOptions _configuration;
        private readonly ICurrentUserId _currentUserId;

        protected BaseUserManagementContext() { }

        public BaseUserManagementContext(UserManagementDbOptions configuration, ICurrentUserId currentUserId)
        {
            _configuration = configuration;
            _currentUserId = currentUserId;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetHistory();
            return await base.SaveChangesAsync(cancellationToken);
        }

        public static BaseUserManagementContext CreateInstance(UserManagementDbOptions configuration, ICurrentUserId currentUserId, string dbType, string connectionString, ILoggerFactory loggerFactory, int commandTimeout = 60)
        {
            switch (dbType.ToUpper())
            {
                case "SQL":
                    {
                        return new UserManagementContext(configuration, currentUserId, connectionString);

                    }
                case "ORACLE":
                    {
                        //var oracleConn = new OracleUserManagementContext(connectionString, loggerFactory);
                        //oracleConn.Database.SetCommandTimeout(TimeSpan.FromSeconds(commandTimeout));
                        return new OracleUserManagementContext(configuration, currentUserId, connectionString, loggerFactory);
                    }
                default:
                    throw new ApplicationException("InvalidDbTypeInConfig");
            }
        }

		public DbSet<History> Histories { get; set; }

        private void SetHistory()
        {
            List<string> skippedProps = new();
            List<string> skippedEntities = new();

            skippedEntities.AddRange(_configuration.SkippedEntities);
            skippedProps.AddRange(_configuration.SkippedProps);

            string[] skippedUserTableProps = ["NormalizedUserName", "NormalizedEmail", "SecurityStamp", "ConcurrencyStamp"];
            skippedProps.AddRange(skippedUserTableProps);
            


            string entityId = "";
            string referenceId = "";

            var newEntities = ChangeTracker.Entries().Where(t => t.State == EntityState.Added);

            foreach (EntityEntry entry in newEntities.ToList())
            {
                var entity = entry.Entity;
                if (entity != null)
                {
                    if (skippedEntities.Contains(entity.GetType().Name))
                        continue;

                    referenceId = "";
                    foreach (var reference in entry.Metadata.GetForeignKeys())
                        foreach (var fkProperty in reference.Properties)
                            referenceId += fkProperty.Name + ":" + entry.Property(fkProperty.Name).CurrentValue + ", ";

                    string newValues = "";
                    var props = entry.CurrentValues.Properties;
                    foreach (var prop in props)
                    {
                        var value = entry.CurrentValues[prop.Name];
                        if (prop.Name == "Id" && _configuration.DbType.ToUpper() == "ORACLE")
                        {
                            entityId = value != null ? value.ToString() : null;
                            continue;
                        }

                        if (value == null || value.GetType().IsSimple())
                        {
                            if (skippedProps.Contains(prop.Name))
                                continue;

                            if (value != null && value is DateTime)
                                newValues += prop.Name + ":" + ((DateTime)value).ToString(HistoryHelper.DefaultDateTimeFormat) + ", ";
                            else
                                newValues += prop.Name + ":" + value + ", ";
                        }
                    }

                    var historyObj = new History()
                    {
                        Action = HistoryAction.Add,
                        EntityType = entry.Entity.GetType().Name,
                        EntityId = entityId,
                        ReferenceId = referenceId,
                        NewData = newValues,
                        AuditDetail=_currentUserId.GetTokenInfo().ToSafeJson(),
                        Date = DateTime.Now
                    };

                    Histories.Add(historyObj);
                }
            }

            var modifiedEntities = ChangeTracker.Entries().Where(t => t.State == EntityState.Modified);

            foreach (EntityEntry entry in modifiedEntities.ToList())
            {
                var entity = entry.Entity;
                if (entity != null)
                {
                    if (skippedEntities.Contains(entity.GetType().Name))
                        continue;

                    referenceId = "";
                    foreach (var reference in entry.Metadata.GetForeignKeys())
                        foreach (var fkProperty in reference.Properties)
                            referenceId += fkProperty.Name + ":" + entry.Property(fkProperty.Name).CurrentValue + ", ";

                    var props = entry.OriginalValues.Properties;
                    string oldValues = "";
                    foreach (var prop in props)
                    {
                        if (prop.Name == "Id")
                        {
                            entityId = entry.OriginalValues[prop.Name] != null ? entry.OriginalValues[prop.Name].ToString() : null;
                            continue;
                        }

                        if (entry.Property(prop.Name).IsModified)
                        {
                            var value = entry.OriginalValues[prop.Name];
                            if (value == null || value.GetType().IsSimple())
                            {
                                if (skippedProps.Contains(prop.Name))
                                    continue;

                                bool isValueChanged = !object.Equals(entry.OriginalValues[prop.Name], entry.CurrentValues[prop.Name]);
                                if (!isValueChanged)
                                    continue;

                                if (value != null && value is DateTime)
                                    oldValues += prop.Name + ":" + ((DateTime)value).ToString(HistoryHelper.DefaultDateTimeFormat) + ",";
                                else
                                    oldValues += prop.Name + ":" + (value ?? null) + ", ";
                            }
                        }
                    }

                    string newValues = "";
                    props = entry.CurrentValues.Properties;
                    foreach (var prop in props)
                    {
                        if (entry.Property(prop.Name).IsModified)
                        {
                            var value = entry.CurrentValues[prop.Name];
                            if (value == null || value.GetType().IsSimple())
                            {
                                if (skippedProps.Contains(prop.Name))
                                    continue;

                                bool isValueChanged = !object.Equals(entry.OriginalValues[prop.Name], entry.CurrentValues[prop.Name]);
                                if (!isValueChanged)
                                    continue;

                                if (value != null && value is DateTime)
                                    newValues += prop.Name + ":" + ((DateTime)value).ToString(HistoryHelper.DefaultDateTimeFormat) + ", ";
                                else
                                    newValues += prop.Name + ":" + value + ", ";
                            }
                        }
                    }

                    var historyObj = new History()
                    {
                        Action = HistoryAction.Edit,
                        EntityType = entry.Entity.GetType().Name,
                        EntityId = entityId,
                        ReferenceId = referenceId,
                        OldData = oldValues,
                        NewData = newValues,
						AuditDetail = _currentUserId.GetTokenInfo().ToSafeJson(),
						Date = DateTime.Now
                    };

                    Histories.Add(historyObj);
                }
            }

            var deletedEntities = ChangeTracker.Entries().Where(t => t.State == EntityState.Deleted);
            foreach (EntityEntry entry in deletedEntities.ToList())
            {
                var entity = entry.Entity;
                if (entity != null)
                {
                    if (skippedEntities.Contains(entity.GetType().Name))
                        continue;

                    referenceId = "";
                    foreach (var reference in entry.Metadata.GetForeignKeys())
                        foreach (var fkProperty in reference.Properties)
                            referenceId += fkProperty.Name + ":" + entry.Property(fkProperty.Name).CurrentValue + ", ";

                    var props = entry.OriginalValues.Properties;
                    string oldValues = "";
                    foreach (var prop in props)
                    {
                        var value = entry.OriginalValues[prop.Name];
                        if (prop.Name == "Id")
                        {
                            entityId = value != null ? value.ToString() : null;
                            continue;
                        }

                        if (value == null || value.GetType().IsSimple())
                        {
                            if (skippedProps.Contains(prop.Name))
                                continue;

                            if (value != null && value is DateTime)
                                oldValues += prop.Name + ":" + ((DateTime)value).ToString(HistoryHelper.DefaultDateTimeFormat) + ", ";
                            else
                                oldValues += prop.Name + ":" + value + ", ";
                        }
                    }

                    var historyObj = new History()
                    {
                        Action = HistoryAction.Delete,
                        EntityType = entry.Entity.GetType().Name,
                        EntityId = entityId,
                        ReferenceId = referenceId,
                        OldData = oldValues,
						AuditDetail = _currentUserId.GetTokenInfo().ToSafeJson(),
						Date = DateTime.Now
                    };

                    Histories.Add(historyObj);
                }
            }
        }
    }
}
