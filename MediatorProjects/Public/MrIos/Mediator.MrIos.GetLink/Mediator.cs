using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.MrIos.GetLink
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            var token = dispatcherMessage.GetExtraValue<string>("MrIosToken");

            if (requestItem.ShouldHashIdentifier)
                using (var sha1 = SHA1.Create("SHA1"))
                {
                    var hashedUniqueId = sha1.ComputeHash(requestItem.UniqueId.ConvertToBytes());
                    requestItem.UniqueId = Convert.ToBase64String(hashedUniqueId);
                }

            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("token",token),
                new KeyValuePair<string, string>("function","link"),
                new KeyValuePair<string, string>("unique_id",requestItem.UniqueId),
                new KeyValuePair<string, string>("app_group_name",requestItem.AppGroupName),

            };
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded"; 
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("MrIos", response.Status);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            response.Link
                        }

                    }.ToJson();
                }
                else
                {
                    if (message.RsCode == 2155 || message.RsCode == 2156) // for token expires 
                    {
                        await cacheService.DeleteKey("mrIosToken");
                        dispatcherMessage.MediatorIndex =
                            dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.MrIos.GetToken");
                        return;
                    }
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                    }.ToJson();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("ExcInOutflow", ex);
                throw new MediatorException("excInOutflow", 0);
            }
        }
    }
}
