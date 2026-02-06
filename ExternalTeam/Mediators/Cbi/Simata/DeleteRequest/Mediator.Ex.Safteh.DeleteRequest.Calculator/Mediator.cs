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
using Mediator.Ex.Safteh.DeleteRequest.Calculator.Models;
using Mediator.Ex.Safteh.DeleteRequest.Calculator.Shares;

namespace Mediator.Ex.Safteh.DeleteRequest.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var bankSignInputRequest = dispatcherMessage.GetExtraValue<string>($"RESPONSE-{MediatorConst.BankSign}")?.JsonDeserialize<BankSignInputRequest>();

                if (bankSignInputRequest == null)
                    throw new MediatorException("NoResponseFromBankSign", (int)RsCodeType.InvalidServerResponse);

                if (bankSignInputRequest.ResultData == null)
                    throw new MediatorException("BankSignResultDataIsNull", (int)RsCodeType.InvalidServerResponse);

                if (!bankSignInputRequest.IsSuccess)
                    throw new MediatorException("BankSignResponseIsUnsuccess", (int)RsCodeType.ProblemInBankSignatureTryAgainFewMinutes);

                var outputRequest = OutputRequest.Create(bankSignInputRequest.ResultData, inputRequest);

                dispatcherMessage.SetExtraValue($"REQUEST-{MediatorConst.DeleteRequestMediatorName}", outputRequest.ToSafeJson());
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
