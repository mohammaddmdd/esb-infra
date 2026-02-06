using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;
using Mediator.Cms.GetCustomerCardsInfo.Helpers;
using Mediator.Cms.GetCustomerCardsInfo.Models;

namespace Mediator.Cms.GetCustomerCardsInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (string.IsNullOrEmpty(requestModel.CustomerNumber))
                {
                    var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                    if (!string.IsNullOrEmpty(customerNumber))
                    {
                        requestModel.CustomerNumber = customerNumber;
                    }
                }

                if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.Cms.GetLimitCustomerCardsInfo"))
                {
                    requestModel.LoadCustomerDeposits = true;
                    await Validators.CheckDepositNumber(requestManager, requestModel);
                }

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.CreateRequest(dispatcherMessage, requestModel);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                if (message.RsCode == 1)
                {
                    var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);

                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, response, client.CryptographyResponsePublicKey);

                    dispatcherMessage.SetExtraValue("CustomerCardsInfoModel", response.Cards.CardVO.Select(x => new { x.CardPAN, x.MainDepositNumber, x.State, x.Cvv2, x.ExpireDate, x.CardType }).ToList().ToJson());
                }
                else
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

