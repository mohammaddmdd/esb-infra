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
using Mediator.Ex.Safteh.GuaranteeFinalize.Calculator.Models;

namespace Mediator.Ex.Safteh.GuaranteeFinalize.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bankSignInputRequest = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.EX.SSO.BANKSIGN")?.JsonDeserialize<BankSignInputRequest>();

                if (bankSignInputRequest == null)
                    throw new MediatorException("NoResponseFromBankSign", 4129);

                if (!bankSignInputRequest.IsSuccess || bankSignInputRequest.ResultData == null)
                    throw new MediatorException("BankSignResponseIsUnsuccessOrResultDataNull", 4202);

                var saftehInputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<SaftehInputRequest>();
                var outputRequest = OutputRequest.Set(bankSignInputRequest, saftehInputRequest);
                dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.EX.SAFTEH.GUARANTEEFINALIZE", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}