using Mediator.Pichak.TransferCheque.SendSMS.Order.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Pichak.TransferCheque.SendSMS.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var resultBody = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.PICHAK.TRANSFERCHEQUE");
                var result = resultBody.JsonDeserialize<ResultInputRequest>();
                if (!result.IsSuccess)
                    dispatcherMessage.EndPointResponse = resultBody;
                else
                {
                    var validApiKeys = dispatcherMessage.ApiOptions["PichakValidApiKeys"];
                    if (!dispatcherMessage.RequestHeaders.ContainsKey("OriginalApiKey") ||
                        !validApiKeys.SplitString(",").Contains(dispatcherMessage.RequestHeaders["OriginalApiKey"].FirstOrDefault()))
                    {
                        logger.LogInformation("ApiKeyIsInvalidSmsDidNotSend");
                        dispatcherMessage.EndPointResponse = resultBody;
                    }
                    else
                    {
                        var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.PICHAK.TRANSFERCHEQUE");
                        if (string.IsNullOrWhiteSpace(body))
                            body = dispatcherMessage.BodyBytes.ConvertToString();

                        var inputRequest = body.JsonDeserialize<InputRequest>();
                        var message = string.Format(dispatcherMessage.ApiOptions["Ex-TransferCheque-Message"], inputRequest.SayadId, PersianDateTimeHelper.Now.ToString("yyyy/MM/dd HH:mm"));
                        var smsType = dispatcherMessage.ApiOptions["Ex-TransferCheque-SmsType"];

                        var outputRequest = OutputRequest.Set(inputRequest, message, smsType);
                        dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.PROXY.KAFKA", outputRequest.ToSafeJson().ConvertToBytes());
                        dispatcherMessage.IsPreMediationStep = true;
                    }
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