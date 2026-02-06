using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.BlockDepositNegativeAmountForBourse.Models;


namespace Mediator.In.Core.BlockDepositNegativeAmountForBourse
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var getInquiryBrokerDepositNumberResponseModel = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.MODERNBANKING.INQUIRYBROKERDEPOSITNUMBER").JsonDeserialize<ResponseModel>();

                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (getInquiryBrokerDepositNumberResponseModel != null 
                    && getInquiryBrokerDepositNumberResponseModel.IsSuccess)
                {
                    if (getInquiryBrokerDepositNumberResponseModel.ResultData?.State != 2)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(4413);                   
                        dispatcherMessage.FlowState = false;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var message =  await requestManager.GetResultMessageByRsCode(0);
                    message.FaMessage = !string.IsNullOrEmpty(getInquiryBrokerDepositNumberResponseModel?.Message) ? getInquiryBrokerDepositNumberResponseModel?.Message : message.FaMessage;
                    message.RsCode = (getInquiryBrokerDepositNumberResponseModel != null && getInquiryBrokerDepositNumberResponseModel.RsCode != null)? getInquiryBrokerDepositNumberResponseModel.RsCode : message.RsCode; 
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        
    }
}