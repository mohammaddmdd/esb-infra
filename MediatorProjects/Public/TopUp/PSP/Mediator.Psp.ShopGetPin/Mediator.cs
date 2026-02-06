using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Psp.ShopGetPin
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var shopToken = dispatcherMessage.GetExtraValue<string>("ShopServiceToken");
                if (string.IsNullOrWhiteSpace(shopToken))
                {
                    await cacheService.DeleteKey("ShopToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Psp.ShopGetToken", StringComparison.OrdinalIgnoreCase));
                    return;
                }

                var inputReq = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                await inputReq.ValidateAsync(requestManager, dispatcherMessage);

                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { shopToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { shopToken };

                var outputReq = OutputRequestModel.Set(inputReq);

                dispatcherMessage.SecondaryBodyBytes = outputReq.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await cacheService.DeleteKey("ShopToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Psp.ShopGetToken", StringComparison.OrdinalIgnoreCase));
                    return;
                }

                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("UnsuccessfulStatusCode", 1197);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var token = dispatcherMessage.GetExtraValue<string>("ShopServiceToken")?.Replace("Bearer ", "");
                var message = await requestManager.GetThirdPartyResultMessages("SHOP", response.ResultCode);
                var clientPublicKey = dispatcherMessage.Client.CryptographyResponsePublicKey;
                dispatcherMessage.EndPointResponse = ResultModel.Set(response, message, token, clientPublicKey, logger).ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
