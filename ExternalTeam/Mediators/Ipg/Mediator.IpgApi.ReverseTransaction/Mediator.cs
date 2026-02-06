using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.IpgApi.ReverseTransaction.Helper;

namespace Mediator.IpgApi.ReverseTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var trxId = dispatcherMessage.GetExtraValue<string>("ShaparakTransactionId");
            var amount = dispatcherMessage.GetExtraValue<string>("ShaparakAmount");
            if (string.IsNullOrEmpty(trxId))
            {
                var reqModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                trxId = reqModel.TransactionId;
                amount = reqModel.Amount;
            }
            HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);
            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(new IPGRequestModel { TransactionId = trxId }.ToJson());
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";

            var reverseTransferCardToCardTransaction = new TransferCardTransaction
            {
                Amount = amount.ToSafeLong(),
                RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime
            };

            dispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>(null, dispatcherMessage.ClientId, reverseTransferCardToCardTransaction, TransactionKind.PayOrderReverse)
            {
                ExtraData = trxId
            });
            
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("ReverseTransactionResponse", dispatcherMessage.EndPointResponse);
                var requestModel = dispatcherMessage.EndPointResponse.JsonDeserialize<IPGResponse>();

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (TransferCardTransaction)transaction.TransactionObject;
                if (requestModel.IsSuccess)
                {
                    transactionObject.ReferenceNumber = requestModel.RefNumber.ToString();
                    transactionObject.SeqNumber = Convert.ToInt32(requestModel.SeqNumber);
                    transactionObject.AdditionalResponseData = "";
                }
                transactionObject.IsSuccess = requestModel.IsSuccess;
                DateTime.TryParse(requestModel.TransDate, out DateTime ipgTransactionDate);
                transactionObject.TransactionDate = ipgTransactionDate;
                transaction.RsCode = requestModel.RsCode;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
