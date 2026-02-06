using Newtonsoft.Json;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models;
using ServiceBus.ORMProvider.Interfaces;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocForPasargadToPod
{                                                                    
    public class IssueDocForPasargadToPodContradictionLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<IssueDocForPasargadToPodContradictionJobOptions, IssueDocForPasargadToPodContradictionLogicProcessor>
    {
        private readonly Configs.Options _options;
      
        private readonly IssueDocForPasargadToPodContradictionService _issueDocForPasargadToPodContradictionService;
        public IssueDocForPasargadToPodContradictionLogicProcessor(ILogger<IssueDocForPasargadToPodContradictionLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler, Configs.Options options,
                                 IssueDocForPasargadToPodContradictionService issueDocForPasargadToPodContradictionService)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _options = options;
            _issueDocForPasargadToPodContradictionService = issueDocForPasargadToPodContradictionService;
        }

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", "IssueDocForPasargadToPoadContradictionJob"))
                Logger.LogInformation("IssueDocForPasargadToPoadContradictionJob DoAct func started.");
            try
            {
                var getIssueDocForPasargodToPayaTransactions = await _issueDocForPasargadToPodContradictionService.GetTransactionsAsync(InputFilterDto.Set(_options.ContradictionOption.MaxPeriodDay, _options.ContradictionOption.StartTime, _options.DbType), ContradictionType.UnKownState);
                if (getIssueDocForPasargodToPayaTransactions.Count > 0)
                {
                    var result = await _issueDocForPasargadToPodContradictionService.ResolveContradictionIssueDocForPasargadToPod(getIssueDocForPasargodToPayaTransactions.Select(s => s.TransactionId));
                    if (result.Count > 0)
                        Logger.LogWarning($@"IssueDocForPasargadToPoadContradictionJob - Faild InquiryTransaction by ids: {JsonConvert.SerializeObject(result.Select(s => new { s.RequestId, s.TransactionId, s.ErrorData }))}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "IssueDocForPasargadToPoadContradictionJobExc");
            }
            Logger.LogInformation("IssueDocForPasargadToPoadContradictionJob DoAct finished.");
        }
    }
}