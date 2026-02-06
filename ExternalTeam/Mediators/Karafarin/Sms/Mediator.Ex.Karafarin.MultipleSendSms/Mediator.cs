using Mediator.Ex.Karafarin.Sms.SmsWithTrackingCode.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Mediator.Ex.Karafarin.MultipleSendSms.Models;
using System.Linq;
using Mediator.Ex.Karafarin.MultipleSendSms.Shared;
using HeadersHelper= Mediator.Ex.Karafarin.Sms.SmsWithTrackingCode.Helpers.HeadersHelper;

namespace Mediator.Ex.Karafarin.MultipleSendSms
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.KarafarinToken);
                if (string.IsNullOrEmpty(token))
                    throw new MediatorException("TokenNull", 1038);

                var body = dispatcherMessage.BodyBytes.ConvertToString();
                body = body.StartsWith('[') ? body : '[' + body + ']';
                var inputRequest = body.JsonDeserialize<List<InputRequest>>();

                if(inputRequest == null || !inputRequest.Any())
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

                if (!Enum.TryParse(dispatcherMessage.ApiOptions["BankName"], out Bank bankName) || bankName == Bank.Unknown)
                    throw new MediatorException("Wrong BankName", 0);


                var ownerNames = dispatcherMessage.ApiOptions[MediatorConst.SmsTypeOwnerMaps]?.SplitString(",")
                                    ?.Select(map => map.SplitString(":"))
                                    ?.ToDictionary(key => key[0].ToLower(), value => value[1]);

                if (!ownerNames.TryGetValue(firstItem.SmsType.ToLower(), out var ownerName) && string.IsNullOrEmpty(ownerName))
                    ownerName = ownerNames.GetValue("default");

                var id = await cacheService.QueuePopAsync<long>(MediatorConst.Sms);
                var outputRequest = OutputRequest.Create(inputRequest.First(), ownerName, id);

                HeadersHelper.AddHeaders(dispatcherMessage, new Dictionary<string, string> { { MediatorConst.Authorization, token } });
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.InvalidServerResponse);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.IsSuccessStatusCode ? 1 : 0);
                var result = Result.Set(message);
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.InvalidServerResponse);
            }
        }
    }
}