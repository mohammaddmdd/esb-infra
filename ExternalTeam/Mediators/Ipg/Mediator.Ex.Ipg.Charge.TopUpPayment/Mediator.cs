using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Ex.Ipg.Charge.TopUpPayment.Helper;

namespace Mediator.Ex.Ipg.Charge.TopUpPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var xmlRequest = request.SetIpgRequest();
                dispatcherMessage.SecondaryBodyBytes = xmlRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
                await AddTransactionAsync(dispatcherMessage, request, logger);
                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var responseBody = response?.Body?.ChargeTopupPaymentResponse?.ChargeTopupPaymentResult;

                if (responseBody == null)
                    throw new Exception("ChargeTopupPaymentResult is null");


                var message = responseBody.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                   await requestManager.GetResultMessageByTitle(responseBody.Result);

                UpdateTransaction(dispatcherMessage, responseBody, message);

                dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseBody).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, RequestModel request, ILogger logger)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", 1038, new List<ErrorItem>() { new ErrorItem() { Code = getTran.RsCode, ParamName = "TransactionId", ParamPath = "TransactionId" } });

            var transactionObj = ChargeTopupPaymentTransaction.Set(request, logger);
            var transaction = new Transaction<ChargeTopupPaymentTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.ChargeTopupPayment);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, ChargeTopupPaymentResult responseBody, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (ChargeTopupPaymentTransaction)transaction.TransactionObject;
            DateTime.TryParse(responseBody.TransDate, out var ipgTransDate);
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.RsCode != 1 && !string.IsNullOrWhiteSpace(responseBody.Message) ? responseBody.Message : message.FaMessage;
            transactionObject.SeqNumber = responseBody.SeqNumber;
            transactionObject.ReferenceNumber = responseBody.RefrenceNumber;
            transactionObject.TransDate = ipgTransDate;
            transactionObject.UnqReferenceNumber = responseBody.ResultData;
        }

        #endregion
    }
}
