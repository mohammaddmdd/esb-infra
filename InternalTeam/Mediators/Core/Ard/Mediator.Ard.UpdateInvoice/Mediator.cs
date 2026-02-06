using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ard.UpdateInvoice
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var invoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(invoice.ToJson());

                //we add reverse transaction for situation where we get timeout from btm
                //if we dont get timeout, we delete this transaction in outflow
                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                var tranObject = new ReverseTransactionModel
                {
                    EsbRequestZone = dispatcherMessage.RequestResponse.EsbRequestZone,
                    RequestUrl = dispatcherMessage.RequestResponse.RequestUrl,
                    ModuleId = dispatcherMessage.RequestResponse.Module.Id,
                    ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id
                };

                var transaction = new Transaction<ReverseTransactionModel>(getTran.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.ConditionalArdReverse)
                {
                    ExtraData = new
                    {
                        invoice.TransferState,
                        invoice.TokenId
                    }.ToJson()
                };
                dispatcherMessage.Transactions.Add(transaction);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    message.RsCode,
                    IsSuccess = false,
                    Message = message.FaMessage,
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));
            }
            catch (Exception ex)
            {
                dispatcherMessage.ContentType = "application/json";
                logger.MediatorInFlowCatch(ex.Message, ex);
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));
                throw new MediatorException(ex.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (dispatcherMessage.Transactions != null && dispatcherMessage.Transactions.Any(x => x.DataKind == (int)TransactionKind.ConditionalArdReverse))
                    {
                        var reverseTransaction = dispatcherMessage.Transactions.Where(x => x.DataKind == (int)TransactionKind.ConditionalArdReverse).FirstOrDefault();
                        dispatcherMessage.Transactions.Remove(reverseTransaction);
                    }
                    var paymentResponse = dispatcherMessage.GetExtraValue<string>("DoPaymentResponse");
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    var paymentState = dispatcherMessage.GetExtraValue<bool>("PaymentState");

                    dispatcherMessage.FlowState = dispatcherMessage.GetExtraValue<bool>("FlowState");

                    if (response.IsSuccess)
                    {
                        var invoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");
                        dispatcherMessage.EndPointResponse = paymentResponse;
                        if (paymentState)
                            await cacheService.RemoveArdPaymentInvoice(invoice);
                    }
                    else
                    {
                        logger.LogWarning("UpdateInvoice was not successfull");
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = false,
                            Message = message.FaMessage,
                            message.RsCode,
                            Token = ""
                        }.ToJson();
                        dispatcherMessage.FlowState = false;
                    }
                    if (!dispatcherMessage.FlowState)
                        dispatcherMessage.ReverseActivation = true;

                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));
            }
        }
        public class Response
        {
            public int RsCode { get; set; }
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public DateTime ResultData { get; set; }
        }

        public class PaymentResponse
        {
            public int RsCode { get; set; }
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
        }
    }
}
