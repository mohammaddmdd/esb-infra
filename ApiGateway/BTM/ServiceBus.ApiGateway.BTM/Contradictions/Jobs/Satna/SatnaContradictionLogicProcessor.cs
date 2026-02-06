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

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Satna
{
    public class SatnaContradictionLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<SatnaContradictionJobOptions, SatnaContradictionLogicProcessor>
    {
        #region properties & constructors
        private readonly Configs.Options _options;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly SatnaContradictionService _satnaContradictionService;

        public SatnaContradictionLogicProcessor(ILogger<SatnaContradictionLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler, Configs.Options options, IDataBaseEngineHandler dataBaseEngineHandler, SatnaContradictionService satnaContradictionService)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _options = options;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _satnaContradictionService = satnaContradictionService;
        }

        #endregion

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", "SatnaContradictionJob"))
                Logger.LogDebug("SatnaContradictionJob DoAct func started.");
            try
            {
                var getSatnaTransactions = await _satnaContradictionService.GetTransactionsAsync(InputFilterDto.Set(_options.ContradictionOption.MaxPeriodDay, _options.ContradictionOption.StartTime, _options.DbType), ContradictionType.UnKownState);
                if (getSatnaTransactions.Count > 0)
                {
                    var result = await _satnaContradictionService.InquiryUnKownStateTransactionAsync(getSatnaTransactions.Select(s => s.TransactionId));
                    if (result.Count > 0)
                        Logger.LogWarning($@"SatnaContradictionJob - Faild InquiryTransaction by ids: {JsonConvert.SerializeObject(result.Select(s => new { s.RequestId, s.TransactionId, s.ErrorData }))}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "SatnaContradictionJobExc");
            }
            Logger.LogDebug("SatnaContradictionJob DoAct finished.");
        }

    }
}

