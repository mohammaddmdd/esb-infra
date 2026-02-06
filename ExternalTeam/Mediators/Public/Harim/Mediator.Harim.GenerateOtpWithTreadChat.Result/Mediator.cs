using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Harim.GenerateOtpWithTreadChat.Result.Shares;
using Mediator.Harim.GenerateOtpWithTreadChat.Result.Models;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var harimGeneralV2Response = dispatcherMessage.GetExtraValue<string>($"{GenerateOtpResultConst.Response}-{GenerateOtpResultConst.GeneralV2Mediator}")?.JsonDeserialize<SuccessHarimGeneralV2Response>();

                if (harimGeneralV2Response.IsSuccess)
                {
                    var botMappings = dispatcherMessage.ApiOptions[GenerateOtpResultConst.BotSmsTypeMap].SplitString(",")
                                     .Select(map => map.SplitString(":"))
                                     .ToDictionary(key => key[0].ToLower(), value => value[1]);
                    var botId = botMappings.GetValue(GenerateOtpResultConst.Default);
                    var podChatIdentityType = dispatcherMessage.ApiOptions[GenerateOtpResultConst.PodChatIdentityType].ToSafeInt();
                    
                    
                    var contactTypeMappings = dispatcherMessage.ApiOptions[GenerateOtpResultConst.ContactSmsTypeMap].ToLower()
                                           .SplitString(";").Select(c => c.SplitString(":"))
                                           .ToDictionary(d => d[0].ToLower(), d => d[1].SplitString(",").ToList());
                    var contactTypes = contactTypeMappings.GetValue(GenerateOtpResultConst.Default);


                    var otpPattern = dispatcherMessage.StaticValues[$"{GenerateOtpResultConst.OtpDescription}"];

                    var otp = !string.IsNullOrEmpty(otpPattern)
                        ? string.Format(otpPattern, harimGeneralV2Response.Otp)
                        : harimGeneralV2Response.Otp;
                    var createThreadSendMessageCalcOrder = contactTypes?.Select(contactType => CreateThreadSendMessageCalcOrderRequest.Create(inputRequest, botId, podChatIdentityType.ToSafeInt(), contactType.ToString(), otp)).ToList();
                    dispatcherMessage.BodyBytes = createThreadSendMessageCalcOrder.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    var unsuccessResult = UnsuccessHarimGeneralV2Response.Create(harimGeneralV2Response);
                    dispatcherMessage.EndPointResponse = unsuccessResult.ToSafeJson();
                    dispatcherMessage.ContentType = GenerateOtpResultConst.JsonContentType;
                }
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
