using System;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Collections.Generic;

namespace Mediator.Switch.PaymentReportWithCardAuth
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestModel = requestContent.JsonDeserialize<RequestModel>();

                var ifInRange = Enum.TryParse<ModernTerminal>(requestModel.Terminal, out ModernTerminal terminal);

                if (!ifInRange)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    var ErrorItemMessage = await requestManager.GetResultMessageByRsCode(2113);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        RsCode = message.RsCode,
                        ErrorList = new List<ErrorItem> { new ErrorItem { Code = 2113, Desc = ErrorItemMessage.FaMessage, ParamName = "Terminal" } }
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var paymentRequestModel = new
                {
                    requestModel.CardNumber,
                    requestModel.Type,
                    requestModel.DateFrom,
                    requestModel.DateTo,
                    requestModel.TimeFrom,
                    requestModel.TimeTo,
                };
                dispatcherMessage.SetExtraValue("paymentRequestModel", paymentRequestModel.ToJson());

                var cardAuthenticateFromSwitch = new CardAuthenticateFromSwitchRequest
                {
                    CardNumber = requestModel.CardNumber,
                    ClientIP = requestModel.ClientIp,
                    Cvv2 = requestModel.CVV2,
                    Pin2 = requestModel.Pin2,
                    ExpireMonth = int.Parse(requestModel.ExpireMonth),
                    ExpireYear = int.Parse(requestModel.ExpireYear),
                    Terminal = terminal,
                };
                dispatcherMessage.SetExtraValue("cardAuthenticateFromSwitch", cardAuthenticateFromSwitch.ToJson());
                dispatcherMessage.IsPreMediationStep = true;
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
