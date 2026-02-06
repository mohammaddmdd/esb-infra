using Mediator.In.Core.BlockAmountForBourse.Response.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using static Mediator.In.Core.BlockAmountForBourse.Response.Models.InquiryBrokerDepositNumberResponseModel;

namespace Mediator.In.Core.BlockAmountForBourse.Response
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inquiryAttorneryDepositResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.ModernBanking.InquiryAttorneryDeposit".ToUpper());
                var inquiryBrokerDepositNumberResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.ModernBanking.InquiryBrokerDepositNumber".ToUpper());
                if (inquiryAttorneryDepositResponse is not null)
                {
                    var inquiryAttorneryDepositResponseModel = inquiryAttorneryDepositResponse.JsonDeserialize<InquiryAttorneryDepositResponseModel>();
                    if (inquiryAttorneryDepositResponseModel.ResultData?.Exists is true)
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(4655);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                if (inquiryBrokerDepositNumberResponse is not null)
                {
                    var inquiryBrokerDepositNumberResponseModel = inquiryBrokerDepositNumberResponse.JsonDeserialize<InquiryBrokerDepositNumberResponseModel>();
                    if (inquiryBrokerDepositNumberResponseModel.IsSuccess)
                    {
                        if (inquiryBrokerDepositNumberResponseModel.ResultData?.State is BrokerAssignmentState.ActiveDelegation)
                        {
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode(4655);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(inquiryBrokerDepositNumberResponseModel.RsCode);
                        message.FaMessage = inquiryBrokerDepositNumberResponseModel.Message;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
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