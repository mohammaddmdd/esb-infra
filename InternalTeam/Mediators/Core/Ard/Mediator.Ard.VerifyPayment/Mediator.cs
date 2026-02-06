using Microsoft.Extensions.Logging;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ard.VerifyPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                //var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                //var requestItem = requestContent.JsonDeserialize<VerifyPaymentRequest>();
                var invoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");
                invoice.OldState = invoice.TransferState; 
                if (invoice.TransferState == (short)ArdInvoiceTransferState.TransferVerified)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        RsCode = 1,
                        IsSuccess = true,
                        Message = "عمليات با موفقيت انجام شد",
                        dispatcherMessage.RequestId,
                        RequestDate = DateTime.Now
                    }.ToJson();
                }
                else
                {
                    if (invoice.TransferState != (short)ArdInvoiceTransferState.VerifyPending)
                        throw new MediatorException("Invalid Transaction State", 1641);

                    invoice.TransferState = (short)ArdInvoiceTransferState.TransferVerified;

                    //var mapper = ServiceLocator.Current?.GetInstance<IMapper>();
                    //dispatcherMessage.Transactions.Add(new Transaction<ArdTransaction>(requestItem.TokenId, dispatcherMessage.ClientId, mapper.Map<ArdTransaction>(invoice), (int)TransactionKind.ArdPayment, TransactionKind.ArdPayment.ToString()));
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(invoice.ToJson());
                    dispatcherMessage.SetExtraValue("Invoice", invoice);
                }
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
                    dispatcherMessage.RequestId,
                    RequestDate = DateTime.Now
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        RsCode = 1,
                        IsSuccess = true,
                        Message = "عمليات با موفقيت انجام شد",
                        dispatcherMessage.RequestId,
                        RequestDate = DateTime.Now
                    }.ToJson();
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1641);
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        IsSuccess = false,
                        Message = message.FaMessage,
                        dispatcherMessage.RequestId,
                        RequestDate = DateTime.Now
                    }.ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }

    public class Response
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string ResultData { get; set; }
    }
}
