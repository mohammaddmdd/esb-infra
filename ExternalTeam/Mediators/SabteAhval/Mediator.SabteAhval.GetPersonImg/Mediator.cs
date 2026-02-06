using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using HeaderHelper = Mediator.SabteAhval.GetPersonImg.Helpers.HeaderHelper;
using Mediator.SabteAhval.GetPersonImg.Models;

namespace Mediator.SabteAhval.GetPersonImg
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions["PublicSabteAhvalUserName"],
                    dispatcherMessage.ApiOptions["PublicSabteAhvalPassword"],
                    dispatcherMessage.ApiOptions["PublicSabteAhvalkeyhanUserId"],
                    dispatcherMessage.ApiOptions["PublicSabteAhvalkeyhanSerialKey"]);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";

                var authHeader = $"{dispatcherMessage.ApiOptions["GsbServiceAuthUserName"]}:{dispatcherMessage.ApiOptions["GsbServiceAuthPassword"]}";
                HeaderHelper.AddAuthHeader(dispatcherMessage, authHeader);
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.getImageSmartResponse?.@return;

                if (response == null)
                    dispatcherMessage.EndPointResponse = FailedResult.Set(await requestManager.GetResultMessageByRsCode(0)).ToJson();
                else if (string.IsNullOrWhiteSpace(response.message) && string.IsNullOrWhiteSpace(response.image))
                    dispatcherMessage.EndPointResponse = FailedResult.Set(await requestManager.GetResultMessageByRsCode(3019)).ToJson();
                else if (string.IsNullOrWhiteSpace(response.message))
                    dispatcherMessage.EndPointResponse = SuccessResult.Set(await requestManager.GetResultMessageByRsCode(1), response).ToJson();
                else
                    dispatcherMessage.EndPointResponse = FailedResult.Set(await requestManager.GetThirdPartyResultMessages("SabteAhval", response.message)).ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
