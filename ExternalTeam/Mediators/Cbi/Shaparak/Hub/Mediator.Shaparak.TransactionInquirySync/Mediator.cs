using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Shaparak.TransactionInquirySync.Models;

namespace Mediator.Shaparak.TransactionInquirySync
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var validationResult = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);

                if (!validationResult.IsSuccess)
                    throw new MediatorException("CheckInputTrxId", validationResult.RsCode);

                dispatcherMessage.ContentType = "application/json";

                if (!validationResult.IsExists || (!string.IsNullOrEmpty(validationResult.Response.TransactionKindStep) && !new[] { "PayOrder" }.Contains(validationResult.Response.TransactionKindStep)))
                    dispatcherMessage.EndPointResponse = FailedResult.Set(await requestManager.GetResultMessageByRsCode(1055)).ToJson();
                else
                {
                    if (validationResult.Response.State == TransactionState.Success)
                    {
                        PayOrderResult payResModel = null;
                        var resBody = validationResult.Response.Body;
                        if (!string.IsNullOrEmpty(resBody))
                            payResModel = resBody.JsonDeserialize<PayOrderResult>();
                        if (payResModel != null)
                        {
                            dispatcherMessage.EndPointResponse = SuccessResult.Set(await requestManager.GetResultMessageByRsCode(1), payResModel?.ResultData, inputRequest.TransactionId, validationResult.Response.State).ToJson();
                            return;
                        }
                    }

                    PayOrderRequest payReqModel = null;
                    var reqBody = validationResult.Response.ReqBody;
                    if (!string.IsNullOrEmpty(reqBody))
                        payReqModel = reqBody.JsonDeserialize<PayOrderRequest>();

                    dispatcherMessage.EndPointResponse = SuccessResult.Set(await requestManager.GetResultMessageByRsCode(1), inputRequest.TransactionId, payReqModel?.Amount, validationResult.Response.RequestDateTime, validationResult.Response.State).ToJson();
                }
            }
            catch (MediatorException me)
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
