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
using Mediator.Ex.Wallet.ChargeRegister.Result.Models;

namespace Mediator.Ex.Wallet.ChargeRegister.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var coreResponse = dispatcherMessage.GetExtraValue<string>("CustomerDetails");
                if (string.IsNullOrWhiteSpace(coreResponse))
                    throw new MediatorException("BodyResponseIsNull", 4129);

                var coreResult = coreResponse.JsonDeserialize<Response>();

                if (!coreResult.IsSuccess)
                    throw new MediatorException("NationalCodeIsInvalid", 4129);

                var cellPhoneNumber = coreResult?.ResultData?.CellPhoneNumber;

                if (string.IsNullOrWhiteSpace(cellPhoneNumber))
                    throw new MediatorException("CellPhoneNumberIsNull", 4129);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var authOutputRequest = OutputRequest.Create(inputRequest, cellPhoneNumber).ToSafeJson();

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.EX.WALLET.WALLETAUTHENTICATETRUST", authOutputRequest);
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