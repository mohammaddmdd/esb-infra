using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ipg.BillPayment.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using Mediator.Ipg.BillPayment.Helper;

namespace Mediator.Ipg.BillPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<BillPaymentRequest>();
                inputRequest.Validate();

                var outputRequest = OutputRequest.Create(inputRequest);

                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
                await AddTransactionAsync(dispatcherMessage, inputRequest, logger);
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
                var response = XmlHelper.CreateInstanceFromXml<BillPaymentActionResult>(dispatcherMessage.EndPointResponse);
                var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) : await requestManager.GetResultMessageByTitle(response.Result);
                if (message.RsCode == 0 && !string.IsNullOrEmpty(response?.Message))
                    message.FaMessage = response.Message;
                UpdateTransaction(dispatcherMessage, response, message);

                dispatcherMessage.EndPointResponse = Result.Set(message, response).ToJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($@"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException mex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, BillPaymentRequest inputRequest, ILogger logger)
        {
            var getTransactionId = await dispatcherMessage.GetTransactionId(inputRequest.TransactionId);
            if (!getTransactionId.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", 1038, new List<ErrorItemWithValue> {
                    ExceptionHelper.GenerateError(getTransactionId.RsCode,"TransactionId",inputRequest.TransactionId)
                    });

            var transactionObj = BillPaymentTransaction.Set(inputRequest, logger);
            var transaction = new Transaction<BillPaymentTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.BillPayment);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, BillPaymentActionResult response, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (BillPaymentTransaction)transaction.TransactionObject;
            DateTime.TryParse(response.TransDate, out var billTransDate);
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.RsCode != 1 && !string.IsNullOrWhiteSpace(response.Message) ? response.Message : message.FaMessage;
            transactionObject.SeqNumber = response.SeqNumber.ToString();
            transactionObject.ReferenceNumber = response.RefrenceNumber.ToString();
            transactionObject.TransDate = !string.IsNullOrEmpty(response.TransDate) ? billTransDate : (DateTime?)null;
        }

        #endregion
    }
}