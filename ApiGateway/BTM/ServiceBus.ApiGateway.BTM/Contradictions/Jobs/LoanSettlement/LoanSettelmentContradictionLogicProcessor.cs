using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.LoanSettlement
{
    public class LoanSettelmentContradictionLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<LoanSettlementContradictionJobOptions, LoanSettelmentContradictionLogicProcessor>
    {
        private readonly Configs.Options _options;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly LoanSettlementContradictionService _loanSettlementContradiction;

        public LoanSettelmentContradictionLogicProcessor(ILogger<LoanSettelmentContradictionLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler, Configs.Options options,
                                 IDataBaseEngineHandler dataBaseEngineHandler, LoanSettlementContradictionService loanSettlementContradictionService)
             : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _options = options;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _loanSettlementContradiction = loanSettlementContradictionService; 

        }
        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", "LoanSettelmentContradictionJob"))
                Logger.LogDebug("LoanSettelmentContradictionJob DoAct func started.");
            try
            {
                var getPayaTransactions = await _loanSettlementContradiction.GetTransactionsAsync(InputFilterDto.Set(_options.ContradictionOption.MaxPeriodDay, _options.ContradictionOption.StartTime, _options.DbType), ContradictionType.UnKownState);
                if (getPayaTransactions.Count > 0)
                {
                    var result = await _loanSettlementContradiction.InquiryUnKownStateTransactionAsync(getPayaTransactions.Select(s => s.TransactionId));
                    if (result.Count > 0)
                        Logger.LogWarning($@"LoanSettelmentContradictionJob - Faild InquiryTransaction by ids: {JsonConvert.SerializeObject(result.Select(s => new { s.RequestId, s.TransactionId, s.ErrorData }))}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "LoanSettelmentContradictionJobExc");
            }
            Logger.LogDebug("LoanSettelmentContradictionJob DoAct finished.");
        }
    }
}
