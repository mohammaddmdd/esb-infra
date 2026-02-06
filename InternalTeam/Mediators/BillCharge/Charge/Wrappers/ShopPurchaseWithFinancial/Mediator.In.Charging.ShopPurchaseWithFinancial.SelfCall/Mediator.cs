using Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isTimeout = dispatcherMessage.GetExtraValue<bool>("IsTimeout");
                if (!isTimeout)
                {
                    var responseShopTopUpChargePurchase = dispatcherMessage.GetExtraValue<string>("Response-Mediator.Charging.ShopTopUpChargePurchase".ToUpper());
                    var responseModel = responseShopTopUpChargePurchase.JsonDeserialize<ShopTopUpChargePurchaseResponseModel>();
                    Message message = await requestManager.GetResultMessageByRsCode(responseModel.RsCode);
                    if (responseModel.IsSuccess)
                    {
                        var transactionCode = dispatcherMessage.GetExtraValue<string>("TransactionCode");
                        var documentNumber = dispatcherMessage.GetExtraValue<string>("DocumentNumber");
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel, transactionCode, documentNumber);
                    }
                    else
                    {
                        var transaction = dispatcherMessage.Transactions.Last();
                        transaction.RsCode = 0;
                        message.FaMessage = responseModel.Message;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var clientGuid = dispatcherMessage.GetExtraValue<string>("ClientGuid");
                    dispatcherMessage.SecondaryBodyBytes = new InputRequestModel
                    {
                        TransactionId = dispatcherMessage.TransactionId,
                        Guid = clientGuid
                    }.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/json";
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<InquiryTransactionsDetailsResponseModel>();
                Message message = await requestManager.GetResultMessageByRsCode(endPointResponseModel.RsCode);
                if (endPointResponseModel.IsSuccess)
                {
                    var transactionCode = dispatcherMessage.GetExtraValue<string>("TransactionCode");
                    var documentNumber = dispatcherMessage.GetExtraValue<string>("DocumentNumber");

                    var globalInputRequestModel = dispatcherMessage.GlobalInputBody.JsonDeserialize<GlobalInputRequestModel>();
                    var transactionId = globalInputRequestModel.TransactionId;
                    var chargeType = globalInputRequestModel.ChargeType.ToSafeString();
                    var mobileNumber = globalInputRequestModel.MobileNumber;
                    var nationalCode = globalInputRequestModel.NationalCode;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, endPointResponseModel, transactionCode, documentNumber, transactionId, chargeType, mobileNumber, nationalCode);
                }
                else
                {
                    var transaction = dispatcherMessage.Transactions.Last();
                    transaction.RsCode = 0;
                    message.FaMessage = endPointResponseModel.Message;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
