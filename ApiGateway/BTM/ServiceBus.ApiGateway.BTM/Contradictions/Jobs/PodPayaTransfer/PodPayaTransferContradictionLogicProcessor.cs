using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models;
using ServiceBus.ORMProvider.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.PodPayaTransfer
{
    public class PodPayaTransferContradictionLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<PodPayaTransferContradictionJobOptions, PodPayaTransferContradictionLogicProcessor>
    {
        private readonly Configs.Options _options;
        private readonly PodPayaTransferContradictionService _podPayaTransferContradictionService;

        public PodPayaTransferContradictionLogicProcessor(ILogger<PodPayaTransferContradictionLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler, Configs.Options options, IDataBaseEngineHandler dataBaseEngineHandler, PodPayaTransferContradictionService podPayaTransferContradictionService)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _options = options;
            _podPayaTransferContradictionService = podPayaTransferContradictionService;
        }

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", "PodPayaTransferContradictionJob"))
                Logger.LogDebug("PodPayaTransferContradictionJob DoAct func started.");

            try
            {
                var podPayaTransferTransactions = await _podPayaTransferContradictionService.GetTransactionsAsync(InputFilterDto.Set(_options.ContradictionOption.MaxPeriodDay, _options.ContradictionOption.StartTime, _options.DbType), ContradictionType.UnKownState);
                if (podPayaTransferTransactions.Count > 0)
                {
                    var result = await _podPayaTransferContradictionService.ResolveContradictionPodPayaTransfer(podPayaTransferTransactions.Select(s => s.TransactionId));
                    if (result.Count > 0)
                        Logger.LogWarning($@"PodPayaTransferContradictionJob - Faild InquiryTransaction by ids: {result.Select(s => new { s.RequestId, s.TransactionId, s.ErrorData }).ToSafeJson()}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "PodPayaTransferContradictionJobExc");
            }
            Logger.LogDebug("PodPayaTransferContradictionJob DoAct finished.");
        }
    }
}