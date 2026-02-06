using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Harim.SendMessageOtp.Proxy.Shares;
using Mediator.Ex.Harim.SendMessageOtp.Proxy.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Harim.SendMessageOtp.Proxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var harimGeneralInputRequest = dispatcherMessage.GetExtraValue<string>($"{GenerateOtpResultConst.Response}-{GenerateOtpResultConst.GeneralV2Mediator}")?.JsonDeserialize<HarimGeneralInputRequest>();
                var hasNotification = dispatcherMessage.GetExtraValue<bool>(GenerateOtpResultConst.HasNotification);
                if (harimGeneralInputRequest.IsSuccess)
                {
                    if (hasNotification)
                    {
                        var botMappings = dispatcherMessage.ApiOptions[GenerateOtpResultConst.BotSmsTypeMap].SplitString(",")
                                         .Select(map => map.SplitString(":"))
                                         .ToDictionary(key => key[0].ToLower(), value => value[1]);
                        var botId = botMappings.GetValue(GenerateOtpResultConst.Default);
                        var podChatIdentityType = dispatcherMessage.ApiOptions[GenerateOtpResultConst.PodChatIdentityType].ToSafeInt();


                        var ContactApiKeyMaps = dispatcherMessage.ApiOptions[GenerateOtpResultConst.ContactApiKeyMap].ToLower()
                                               .SplitString(";").Select(c => c.SplitString(":"))
                                               .ToDictionary(d => d[0].ToLower(), d => d[1].SplitString(",").ToList());

                        if (!ContactApiKeyMaps.TryGetValue(dispatcherMessage.ApiKey, out List<string> contactApiKeys))
                            contactApiKeys = ContactApiKeyMaps.GetValue(GenerateOtpResultConst.Default);

                        //var contactTypes = contactTypeMappings.GetValue(GenerateOtpResultConst.Default);

                        var otpPattern = dispatcherMessage.ApiOptions[$"{GenerateOtpResultConst.OtpDescription}"];

                        var otp = !string.IsNullOrEmpty(otpPattern)
                            ? string.Format(otpPattern, harimGeneralInputRequest.Otp)
                            : harimGeneralInputRequest.Otp;
                        //var createThreadSendMessageCalcOrder = contactTypes?.Select(contactType => CreateThreadSendMessageCalcOrderRequest.Create(inputRequest, botId, podChatIdentityType.ToSafeInt(), contactType.ToString(), otp)).ToList();
                        var outputRequest = contactApiKeys?.Select(contactApiKey => OutputRequest.Create(inputRequest, botId, podChatIdentityType.ToSafeInt(), contactApiKey, otp)).ToList();
                        dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    }
                    else
                        await GenerateEndpoint(dispatcherMessage, requestManager, (int)RsCodeType.SuccessResult);
                }
                else
                    await GenerateEndpoint(dispatcherMessage, requestManager, harimGeneralInputRequest.RsCode);

                dispatcherMessage.ContentType = GenerateOtpResultConst.JsonContentType;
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


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var rsCode = dispatcherMessage.StatusCode == HttpStatusCode.OK ? RsCodeType.SuccessResult : RsCodeType.UnknownError;
            var message = await requestManager.GetResultMessageByRsCode((int)rsCode);
            var result = Result.Create(message);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.ContentType = GenerateOtpResultConst.JsonContentType;
        }
        #region PRIVATE METHODS
        private async Task GenerateEndpoint(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var result = Result.Create(message);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
        }
        #endregion
    }
}
