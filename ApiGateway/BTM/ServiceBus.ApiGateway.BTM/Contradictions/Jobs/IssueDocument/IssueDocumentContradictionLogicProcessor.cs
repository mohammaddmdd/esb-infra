using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models;
using ServiceBus.ORMProvider.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocument
{
    public class IssueDocumentContradictionLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<IssueDocumentContradictionJobOptions, IssueDocumentContradictionLogicProcessor>
    {
        private readonly Configs.Options _options;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly IssueDocumentContradictionService _issueContradictionService;
        public IssueDocumentContradictionLogicProcessor(ILogger<IssueDocumentContradictionLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler, Configs.Options options, IDataBaseEngineHandler dataBaseEngineHandler, IssueDocumentContradictionService issueDocumentContradictionService)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _options = options;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _issueContradictionService = issueDocumentContradictionService;
        }

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", "IssueDocContradictionJob"))
                Logger.LogDebug("IssueDocContradictionJob DoAct func started.");
            try
            {
                var getPayaTransactions = await _issueContradictionService.GetTransactionsAsync(InputFilterDto.Set(_options.ContradictionOption.MaxPeriodDay, _options.ContradictionOption.StartTime, _options.DbType), ContradictionType.UnKownState);
                if (getPayaTransactions.Count > 0)
                {
                    var result = await _issueContradictionService.InquiryUnKownStateTransactionAsync(getPayaTransactions.Select(s => s.TransactionId));
                    if (result.Count > 0)
                        Logger.LogWarning($@"IssueDocContradictionJob - Faild InquiryTransaction by ids: {JsonConvert.SerializeObject(result.Select(s => new { s.RequestId, s.TransactionId, s.ErrorData }))}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "IssueDocContradictionJobExc");
            }
            Logger.LogDebug("IssueDocContradictionJob DoAct finished.");
        }
    }
}
