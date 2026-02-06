using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;

namespace Mediator.Cms.GetLimitCustomerCardsInfo
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

                var customerCardsInfoModel = dispatcherMessage.GetExtraValue<string>("CustomerCardsInfoModel").JsonDeserialize<List<CustomerCardsInfoModel>>();

                if (customerCardsInfoModel.Any(x => x.MainDepositNumber == requestModel.DepositNumber))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = customerCardsInfoModel.Where(x => x.MainDepositNumber == requestModel.DepositNumber)
                        .Select(x => new
                        {
                            CardPan = x.CardPAN,
                            CardType = x.CardType,
                            Status = x.State,
                            x.Cvv2,
                            x.ExpireDate
                        })
                    }.ToJson();
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(2164);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                }
                dispatcherMessage.IsPreMediationStep = true;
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
        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }

    }
}
