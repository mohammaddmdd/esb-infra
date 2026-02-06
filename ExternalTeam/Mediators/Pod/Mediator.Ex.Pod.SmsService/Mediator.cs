using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Pod.SmsService.Models;
using Mediator.Ex.Pod.SmsService.Shares;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using HeadersHelper = Mediator.Ex.Pod.SmsService.Helper.HeadersHelper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Pod.SmsService
{
    public class Mediator : IMediator
    {

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                body = body.StartsWith('[') ? body : '[' + body + ']';
                var inputRequest = body.JsonDeserialize<List<InputRequest>>();

                if (inputRequest == null || !inputRequest.Any())
                    throw new MediatorException("InputNull", 1038);

                foreach (var item in inputRequest)
                    if (item.IsBadRequest())
                        throw new MediatorException("Check Input", 1038);

                var firstItem = inputRequest.First();

                if (dispatcherMessage.ApiOptions.TryGetValue("SendSms_ActiveSmsType", out var activeSmsTypeStr) && !string.IsNullOrEmpty(activeSmsTypeStr))
                {
                    var activeSmsTypes = activeSmsTypeStr.SplitString(",").ToList();
                    if (!activeSmsTypes.Any(a => a.Equals(firstItem.SmsType, StringComparison.OrdinalIgnoreCase)))
                        throw new MediatorException($"SmsTypeNotActive:{firstItem.SmsType}", 0);
                }

                var token = dispatcherMessage.ApiOptions["Ex-PodToken"];
                HeadersHelper.AddHeaders(dispatcherMessage, new Dictionary<string, string> { { "apiToken", token } });
                
                var smsTypes = dispatcherMessage.ApiOptions["Ex-PodSmsTypeMap"]?.SplitString(",")
                                    ?.Select(map => map.SplitString(":"))
                                    ?.ToDictionary(key => key[0].ToLower(), value => value[1]); 

                if(!smsTypes.TryGetValue(firstItem.SmsType.ToLower(),out var smsTypeId) && string.IsNullOrEmpty(smsTypeId))
                    smsTypeId = smsTypes.GetValue("default");

                var outputRequest = OutputRequest.Create(inputRequest.First(), dispatcherMessage.RequestId, smsTypeId.ToSafeLong());
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                Message message;
                if (dispatcherMessage.IsSyncQueueRequest)
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ResponseIsEmpty", 0);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response is null)
                        throw new MediatorException("ResponseIsNull", 0);

                    message = await requestManager.GetResultMessageByRsCode(!response.HasError ? 1 : 0);
                }
                else
                    message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? 1 : 0);

                var result = Result.Set(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
