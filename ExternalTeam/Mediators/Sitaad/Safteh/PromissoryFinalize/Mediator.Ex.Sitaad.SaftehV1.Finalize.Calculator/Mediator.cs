using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.SaftehV1.Finalize.Calculator.Models;
using Mediator.Ex.Sitaad.SaftehV1.Finalize.Calculator.Shared;

//ESBEX-3933
namespace Mediator.Ex.Sitaad.SaftehV1.Finalize.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bankSignInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.BankSignMediatorName}")?.JsonDeserialize<BankSignInputRequest>();

                if (bankSignInputRequest is null)
                    throw new MediatorException("BankSignResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (!bankSignInputRequest.IsSuccess || bankSignInputRequest.ResultData == null)
                    throw new MediatorException("BankSignResponseIsUnsuccessOrResultDataNull", (int)RsCodeType.ProblemInBankSignatureTryAgainFewMinutes);

                var saftehInputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<SaftehInputRequest>();
                var outputRequest = OutputRequest.Set(bankSignInputRequest, saftehInputRequest);

                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.GuaranteeFinalizeMediatorName}", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.SettlementFinalizeMediatorName}", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.GradualFinalizeMediatorName}", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.EndorsementFinalizeMediatorName}", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.PromissoryPublishFinalizeMediatorName}", outputRequest.ToSafeJson());
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
