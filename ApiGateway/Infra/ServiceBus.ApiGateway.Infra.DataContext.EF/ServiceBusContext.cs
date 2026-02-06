using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF
{
    public class ServiceBusContext : BaseContext
    {
        private readonly CustomConfigurationRoot _customConfig;
        public ServiceBusContext(ICurrentUser currentUser, CustomConfigurationRoot customConfig)
            : base(currentUser, customConfig)
        {
            _customConfig = customConfig;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
                .UseSqlServer(_customConfig.ConnectionString,
                x =>
                {
                    x.MigrationsHistoryTable("A0EsbMigrationsHistory", "dbo");
                });
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ArdPaymentInvoiceConfiguration());
            modelBuilder.ApplyConfiguration(new BankConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleItemConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleMapConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleOutputTypeConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleTemplateConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleTemplateMediatorConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleTemplatePropConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleTemplatePropOperatorConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleTemplatePropTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ClientConfiguration());
            modelBuilder.ApplyConfiguration(new ClientInfoAccessConfiguration());
            modelBuilder.ApplyConfiguration(new ClientInfoServiceMappingConfiguration());
            modelBuilder.ApplyConfiguration(new ClientIpConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new HeaderConfiguration());
            modelBuilder.ApplyConfiguration(new InvoiceConfiguration());
            modelBuilder.ApplyConfiguration(new InvoiceItemConfiguration());
            modelBuilder.ApplyConfiguration(new MediatorConfiguration());
            modelBuilder.ApplyConfiguration(new MediatorRegexConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiCacheItemConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiInputOutputTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiRegexConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiStepConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiStepDataMappingConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiStepDecisionConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiStepPropMappingConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiPropConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleEndPointConfiguration());
            modelBuilder.ApplyConfiguration(new ReferenceNumberConfiguration());
            modelBuilder.ApplyConfiguration(new RegexRollConfiguration());
            modelBuilder.ApplyConfiguration(new RequestCacheConfiguration());
            modelBuilder.ApplyConfiguration(new RequestEndPointConfiguration());
            modelBuilder.ApplyConfiguration(new RequestLogConfiguration());
            modelBuilder.ApplyConfiguration(new ResultMessageConfiguration());
            modelBuilder.ApplyConfiguration(new ScopeConfiguration());
            modelBuilder.ApplyConfiguration(new SoapModuleApiReplaceItemConfiguration());
            modelBuilder.ApplyConfiguration(new StaticHeaderConfiguration());
            modelBuilder.ApplyConfiguration(new SubscriptionApiConfiguration());
            modelBuilder.ApplyConfiguration(new SubscriptionApiPriceConfiguration());
            modelBuilder.ApplyConfiguration(new SubscriptionApiRuleConfiguration());
            modelBuilder.ApplyConfiguration(new SubscriptionConfiguration());
            modelBuilder.ApplyConfiguration(new SubscriptionEndpointConfiguration());
            modelBuilder.ApplyConfiguration(new SubscriptionIpLimitationConfiguration());
            modelBuilder.ApplyConfiguration(new SystemHeaderConfiguration());
            modelBuilder.ApplyConfiguration(new SystemSettingConfiguration());
            modelBuilder.ApplyConfiguration(new ThirdPartyMsgMappingConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionIdsConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionMappingConfiguration());
            modelBuilder.ApplyConfiguration(new TransformHeaderConfiguration());
            modelBuilder.ApplyConfiguration(new AppSettingConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiAppSettingConfiguration());
            modelBuilder.ApplyConfiguration(new StaticValueConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessRuleTemplatePropTypeMapConfiguration());
            modelBuilder.ApplyConfiguration(new AMQueueConfiguration());
            modelBuilder.ApplyConfiguration(new HistoryConfiguration());
            modelBuilder.ApplyConfiguration(new EventBusTopicConfiguration());
            modelBuilder.ApplyConfiguration(new EventBusTopicModuleApiConfiguration());
            modelBuilder.ApplyConfiguration(new ClientAccountConfiguration());
            modelBuilder.ApplyConfiguration(new ExecutorZoneConfiguration());
            modelBuilder.ApplyConfiguration(new SmsNotifStatusConfiguration());
            modelBuilder.ApplyConfiguration(new BankBinConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionsFailedToProcessOverQueueConfiguration());
            modelBuilder.ApplyConfiguration(new CurrentCircuitBreakerStateConfiguration());
            modelBuilder.ApplyConfiguration(new FileConfiguration());
            modelBuilder.ApplyConfiguration(new TerminalConfiguration());
            modelBuilder.ApplyConfiguration(new ReferenceNumberSettingConfiguration());
            modelBuilder.ApplyConfiguration(new ModuleApiStepClientConfiguration());
            modelBuilder.ApplyConfiguration(new NodeConfiguration());
            modelBuilder.ApplyConfiguration(new AMQueueNodeConfiguration());
            modelBuilder.ApplyConfiguration(new InfraAppSettingConfiguration());
            modelBuilder.ApplyConfiguration(new InfraAppSettingValueConfiguration());
            modelBuilder.ApplyConfiguration(new BankVersionConfiguration());
        }
    }
}