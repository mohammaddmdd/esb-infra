using System;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ard.CancelTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var invoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");

                if (invoice == null)
                    throw new MediatorException("Invoice not found", 1001);

                ////لغو تراکنش فقط برای مواردی است که حساب واسط در درخواست اولیه دارای مقدار باشد
                //if (string.IsNullOrWhiteSpace(invoice.EscrowAccNo))
                //    throw new MediatorException("Escrow Account Number Not Exists", 1642);

                if (!IsInvoiceCancelValid(invoice.TransferState))
                    throw new MediatorException("Invalid Transaction State", 1641);

                // dispatcherMessage.Transactions.Add(new Transaction<ReverseJobInfo>(requestItem.TokenId, dispatcherMessage.ClientId, new ReverseJobInfo()));
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(invoice.ToJson());
                dispatcherMessage.SetExtraValue("Invoice", invoice);
                dispatcherMessage.ContentType = "application/json";
                //invoice.TransactionId = (await dispatcherMessage.GetTransactionId()).TransactionId;
                //dispatcherMessage.EndPointResponse = invoice.ToJson();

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
                logger.MediatorInFlowCatch(ex.Message, ex);
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));
                throw new MediatorException(ex.Message, 0);
            }
        }

        private bool IsInvoiceCancelValid(short transferState)
        {
            return
                //TransferState == (short)ArdInvoiceTransferState.TransferFailed || reverse with system
                transferState == (short)ArdInvoiceTransferState.TransferVerified ||
                transferState == (short)ArdInvoiceTransferState.VerifyPending ||
                transferState == (short)ArdInvoiceTransferState.TransferFromEscrowToDestFailed;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        IsSuccess = false,
                        Message = message.FaMessage,
                    }.ToJson();
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                    if (response.IsSuccess)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            RsCode = 1,
                            IsSuccess = true,
                            Message = "عمليات با موفقيت انجام شد",
                            response.ResultData.SecondDocNumber,
                            Token = response.ResultData.TokenId
                        }.ToJson();
                        logger.LogWarning("Cancel transaction was successfull");
                    }
                    else
                    {
                        logger.LogWarning("Cancel transaction was not successfull");
                        dispatcherMessage.EndPointResponse = new
                        {
                            response.RsCode,
                            response.IsSuccess,
                            response.Message
                        }.ToJson();
                    }
                }
           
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
    }

    class Request
    {
        public string TokenId { get; set; }
    }
    public class Response
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ArdPaymentInvoiceModel ResultData { get; set; }
    }
    public class DestinationAccountInformation
    {
        public string AccountNumber { get; set; }
        public long Amount { get; set; }
        public string DestinationComment { get; set; }

    }
}
