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
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.ReceiveInstallmentPod
{
    public class ReceiveInstallmentPodContradictionLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<ReceiveInstallmentPodContradictionJobOptions, ReceiveInstallmentPodContradictionLogicProcessor>
    {
        private readonly Configs.Options _options;
        private readonly ReceiveInstallmentPodContradictionService _receiveInstallmentPodContradictionService;

        public ReceiveInstallmentPodContradictionLogicProcessor(ILogger<ReceiveInstallmentPodContradictionLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler, Configs.Options options, ReceiveInstallmentPodContradictionService receiveInstallmentPodContradictionService)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _options = options;
            _receiveInstallmentPodContradictionService = receiveInstallmentPodContradictionService;
        }

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", "ReceiveInstallmentPodContradictionJob"))
                Logger.LogDebug("ReceiveInstallmentPodContradictionJob DoAct func started.");

            try
            {
                var receiveInstallmentPodTransactions = await _receiveInstallmentPodContradictionService.GetTransactionsAsync(InputFilterDto.Set(_options.ContradictionOption.MaxPeriodDay, _options.ContradictionOption.StartTime, _options.DbType), ContradictionType.UnKownState);
                if (receiveInstallmentPodTransactions.Count > 0)
                {
                    var result = await _receiveInstallmentPodContradictionService.ResolveContradictionReceiveInstallmentPod(receiveInstallmentPodTransactions.Select(s => s.TransactionId));
                    if (result.Count > 0)
                        Logger.LogWarning($@"ReceiveInstallmentPodContradictionJob - Faild InquiryTransaction by ids: {result.Select(s => new { s.RequestId, s.TransactionId, s.ErrorData }).ToSafeJson()}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "ReceiveInstallmentPodContradictionJobExc");
            }

            Logger.LogDebug("ReceiveInstallmentPodContradictionJob DoAct finished.");
        }
    }
}