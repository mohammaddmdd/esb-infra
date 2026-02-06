using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Microsoft.Extensions.Logging;
using File = ServiceBus.ApiGateway.Core.Business.Entities.File;
using ServiceBus.ApiGateway.Core.Infra;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF
{
	public abstract class BaseContext : DbContext
	{
		private IDbContextTransaction _currentTransaction;
		protected ICurrentUser _currentUser;
		private readonly CustomConfigurationRoot _configuration;

		public DbSet<SystemSetting> SystemSettings { get; set; }
		public DbSet<RequestLog> RequestLogs { get; set; }
		public DbSet<Client> Clients { get; set; }
		public DbSet<ClientInfoAccess> ClientInfoAccess { get; set; }
		public DbSet<ClientInfoServiceMapping> ClientInfoServiceMapping { get; set; }
		public DbSet<ResultMessage> ResultMessages { get; set; }
		public DbSet<ThirdPartyMsgMapping> ThirdPartyMsgMappings { get; set; }
		public DbSet<Subscription> Subscriptions { get; set; }
		public DbSet<Module> Modules { get; set; }
		public DbSet<ModuleEndPoint> ModuleEndPoints { get; set; }
		public DbSet<Customer> Customers { get; set; }
		public DbSet<SubscriptionEndpoint> SubscriptionEndpoints { get; set; }
		public DbSet<SubscriptionApiRule> SubscriptionApiRules { get; set; }
		public DbSet<SubscriptionApi> SubscriptionApis { get; set; }
		public DbSet<SubscriptionIpLimitation> SubscriptionIpLimitations { get; set; }
		public DbSet<ModuleApi> ModuleApis { get; set; }
		public DbSet<SoapModuleApiReplaceItem> SoapModuleApiReplaceItems { get; set; }
		public DbSet<Header> Headers { get; set; }
		public DbSet<Invoice> Invoices { get; set; }
		public DbSet<TransactionId> TransactionId { get; set; }
		public DbSet<InvoiceItem> InvoiceItems { get; set; }
		public DbSet<SubscriptionApiPrice> SubscriptionApiPrices { get; set; }
		// public DbSet<ArdPaymentInvoice> ArdPaymentInvoices { get; set; }
		public DbSet<TransactionMapping> TransactionMappings { get; set; }
		public DbSet<ModuleApiStep> ModuleApiSteps { get; set; }
		public DbSet<ModuleApiStepDataMapping> ModuleApiStepDataMapping { get; set; }
		public DbSet<ModuleApiStepDecision> ModuleApiStepDecisions { get; set; }
		public DbSet<ModuleApiStepPropMapping> ModuleApiStepPropMappings { get; set; }
		public DbSet<ModuleApiProp> ModuleApiProps { get; set; }
		public DbSet<Mediator> Mediators { get; set; }
		public DbSet<RegexRoll> RegexRolls { get; set; }
		public DbSet<MediatorRegex> MediatorRegexs { get; set; }
		public DbSet<ReferenceNumber> ReferenceNumbers { get; set; }
		public DbSet<RequestEndPoint> RequestEndPoints { get; set; }
		public DbSet<ModuleApiRegex> ModuleApiRegexes { get; set; }
		public DbSet<Scope> Scope { get; set; }
		public DbSet<ScopeModuleApi> ScopeModuleApis { get; set; }
		public DbSet<ClientIp> ClientIps { get; set; }
		public DbSet<BusinessRuleTemplate> BusinessRuleTemplates { get; set; }
		public DbSet<BusinessRuleTemplateProp> BusinessRuleTemplateProps { get; set; }
		public DbSet<BusinessRuleTemplatePropType> BusinessRuleTemplatePropTypes { get; set; }
		public DbSet<BusinessRuleTemplateMediator> BusinessRuleTemplateMediators { get; set; }
		public DbSet<ModuleApiInputOutputType> ModuleApiInputOutputTypes { get; set; }
		public DbSet<Bank> Banks { get; set; }
		public DbSet<BusinessRuleTemplatePropOperator> BusinessRuleTemplatePropOperators { get; set; }
		public DbSet<BusinessRule> BusinessRules { get; set; }
		public DbSet<BusinessRuleItem> BusinessRuleItems { get; set; }
		public DbSet<BusinessRuleTemplatePropTypeMap> BusinessRuleTemplatePropTypeMaps { get; set; }
		public DbSet<BusinessRuleMap> BusinessRuleMaps { get; set; }
		public DbSet<BusinessRuleOutputType> BusinessRuleOutputTypes { get; set; }
		public DbSet<StaticHeader> StaticHeaders { get; set; }
		public DbSet<SystemHeader> SystemHeaders { get; set; }
		public DbSet<TransformHeader> TransformHeaders { get; set; }
		public DbSet<ModuleApiCacheItem> ModuleApiCacheItems { get; set; }
		public DbSet<ModuleApiPostman> ModuleApiPostmans { get; set; }
		public DbSet<ModuleApiPostmanItem> ModuleApiPostmanItems { get; set; }
		public DbSet<RequestCache> RequestCaches { get; set; }
		public DbSet<AppSetting> AppSettings { get; set; }
		public DbSet<ModuleApiAppSetting> ModuleApiAppSettings { get; set; }
		public DbSet<StaticValue> StaticValues { get; set; }
		public DbSet<AMQueue> AMQueues { get; set; }
		public DbSet<EventBusTopic> EventBusTopics { get; set; }
		public DbSet<EventBusTopicModuleApi> EventBusTopicModuleApis { get; set; }
		public DbSet<History> Histories { get; set; }
		public DbSet<Throttle> Throttles { get; set; }
		public DbSet<ClientAccount> ClientAccounts { get; set; }
		public DbSet<ClientBusinessRuleAccess> ClientBusinessRuleAccesses { get; set; }
		public DbSet<CircuitbreakeStateChangeHistory> CircuitbreakeStateChangeHistorys { get; set; }
		public DbSet<CurrentCircuitBreakerState> CurrentCircuitBreakerStates { get; set; }
		public DbSet<ExecutorZone> ExecutorZones { get; set; }
		public DbSet<SmsNotifStatus> SmsNotifStatus { get; set; }
		public DbSet<TransactionsFailedToProcessOverQueue> TransactionsFailedToProcessOverQueues { get; set; }
		public DbSet<File> Files { get; set; }
		public DbSet<BankBin> BankBins { get; set; }
		public DbSet<Terminal> Terminals { get; set; }
		public DbSet<ReferenceNumberSetting> ReferenceNumberSettings { get; set; }
		public DbSet<ModuleApiStepClient> ModuleApiStepClients { get; set; }
		public DbSet<Node> Nodes { get; set; }
		public DbSet<AMQueueNode> AMQueueNodes { get; set; }
		public DbSet<InfraAppSetting> InfraAppSettings { get; set; }
		public DbSet<InfraAppSettingValue> InfraAppSettingValues { get; set; }
		public DbSet<BankVersion> BankVersions { get; set; }


		public BaseContext(ICurrentUser currentUser, CustomConfigurationRoot configuration)//IConfigurationRoot configuration) 
		{
			_currentUser = currentUser;
			_configuration = configuration;
		}

		public override int SaveChanges()
		{
			SetTimestamps();
			return base.SaveChanges();
		}

		public int SaveChangesAsNoTrack()
		{
			try
			{
				SetTimestamps();
				return base.SaveChanges();
			}
			catch (Exception)
			{
				ResetContextState();
				throw;
			}
		}

		private void ResetContextState() => this.ChangeTracker.Entries()
		.Where(e => e.Entity != null).ToList()
		.ForEach(e => e.State = EntityState.Detached);

		public override Task<int> SaveChangesAsync(CancellationToken cancellationToken)
		{
			try
			{
				SetTimestamps();
				return base.SaveChangesAsync(cancellationToken);
			}
			catch (DbUpdateException ex)
			{
				var errorMessages = ex.Entries
					.SelectMany(x => x.Members)
					.Select(x => x.EntityEntry);

				var fullErrorMessage = string.Join("; ", errorMessages);
				var exceptionMessage = string.Concat(ex.Message, " The validation errors are: ", fullErrorMessage);
				throw new DbUpdateException(exceptionMessage, ex.InnerException);
			}
		}

		private void SetTimestamps()
		{
			var now = DateTime.Now;

			List<EntityEntry<IEntity>> addedEntities = ChangeTracker.Entries<IEntity>().Where(entity => entity.State == EntityState.Added).ToList();
			foreach (var entity in addedEntities)
			{
				entity.Entity.CreatedAt = now;
				entity.Entity.UpdatedAt = now;
				entity.Entity.CreatedBy = 0;
				entity.Entity.UpdatedBy = 0;
				entity.Entity.Version = 1;
			}

			List<EntityEntry<IEntity>> modifiedEntities = ChangeTracker.Entries<IEntity>().Where(entity => entity.State == EntityState.Modified).ToList();
			foreach (var entity in modifiedEntities)
			{
				entity.Entity.UpdatedAt = now;
				entity.Entity.UpdatedBy = 0;
				entity.Entity.Version += 1;
			}
		}

		private void SetHistory()
		{
			//var historyOptions = _configuration.HistoryOptions;//_configuration.GetSection(nameof(HistoryOptions)).Get<HistoryOptions>();

			string[] skippedProps = _configuration.HistoryOptions.SkippedProps;
			string[] skippedEntities = _configuration.HistoryOptions.SkippedEntities;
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
						AuditDetail = _currentUser.GetTokenInfo().ToSafeJson(),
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

								if (value != null && value is DateTime)
									oldValues += prop.Name + ":" + ((DateTime)value).ToString(HistoryHelper.DefaultDateTimeFormat) + ",";
								else
									oldValues += prop.Name + ":" + value ?? null + ", ";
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
						AuditDetail = _currentUser.GetTokenInfo().ToSafeJson(),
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
						AuditDetail = _currentUser.GetTokenInfo().ToSafeJson(),
						Date = DateTime.Now
					};

					Histories.Add(historyObj);
				}
			}
		}

		public void BeginTransaction()
		{
			try
			{
				if (_currentTransaction != null)
				{
					return;
				}

				_currentTransaction = Database.BeginTransaction(IsolationLevel.ReadCommitted);
			}
			catch (Exception)
			{
				// todo: log transaction exception
				throw;
			}
		}

		public void CloseTransaction()
		{
			CloseTransaction(exception: null);
		}

		public void CloseTransaction(Exception exception)
		{
			try
			{
				if (_currentTransaction != null && exception != null)
				{
					// todo: log exception
					_currentTransaction.Rollback();
					return;
				}

				SaveChanges();

				if (_currentTransaction != null)
				{
					_currentTransaction.Commit();
				}
			}
			catch (Exception)
			{
				// todo: log exception
				if (_currentTransaction != null)
				{
					_currentTransaction.Rollback();
				}

				throw;
			}
			finally
			{
				if (_currentTransaction != null)
				{
					_currentTransaction.Dispose();
					_currentTransaction = null;
				}
			}
		}

		public Task<int> SaveChangesAsync(bool PersistHistory = false)
		{
			SetTimestamps();

			if (PersistHistory)
				SetHistory();

			return base.SaveChangesAsync();
		}


		public static BaseContext CreateContext(ICurrentUser currentUser, CustomConfigurationRoot configuration, ILoggerFactory loggerFactory)
		{
			switch (configuration.DbType.ToUpper())
			{
				case "SQL":
					return new ServiceBusContext(currentUser, configuration);
				case "ORACLE":
					//var oracleConn = new OracleServiceBusContext(currentUser, configuration, loggerFactory);
					//oracleConn.Database.SetCommandTimeout(configuration.CommandTimeout);
					return new OracleServiceBusContext(currentUser, configuration, loggerFactory);
				default:
					throw new ApplicationException("InvalidDbTypeInConfig");

			}
		}
	}
}
