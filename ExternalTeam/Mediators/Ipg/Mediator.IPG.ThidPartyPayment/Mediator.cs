using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.IPG.ThidPartyPayment.Shared;
using Mediator.IPG.ThidPartyPayment.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.IPG.ThidPartyPayment.Helpers;

namespace Mediator.IPG.ThidPartyPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ThidPartyPaymentConsts.XmlContentType;
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                await AddTransactionAsync(dispatcherMessage, inputRequest, logger);
                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", (int)ResultCodeTypes.OperationFailedProblem);

                var message = response.IsSuccess ?
                    await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.SuccessResult) :
                    await requestManager.GetResultMessageByTitle(response.Result);

                message.FaMessage = message.RsCode != (int)ResultCodeTypes.SuccessResult && !string.IsNullOrWhiteSpace(response.Message)
                                    ? response.Message?.Split('#')?[0]
                                    : message.FaMessage;

                dispatcherMessage.EndPointResponse = Result.Create(response, message).ToJson();
                dispatcherMessage.ContentType = ThidPartyPaymentConsts.JsonContentType;
                UpdateTransaction(dispatcherMessage, response, message);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }
        }

        #region private methods

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, ILogger logger)
        {
            var getTransactionId = await dispatcherMessage.GetTransactionId(inputRequest.TransactionId);
            if (!getTransactionId.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", (int)ResultCodeTypes.WrongInputParameters, new List<ErrorItemWithValue> {
                    ExceptionHelper.GenerateError(getTransactionId.RsCode,"TransactionId",inputRequest.TransactionId)
                    });

            var transactionObject = ThirdPartyPaymentTransaction.Create(inputRequest, logger);
            var transaction = new Transaction<ThirdPartyPaymentTransaction>(getTransactionId.TransactionId, dispatcherMessage.Client.Id, transactionObject, TransactionKind.ThirdPartyPayment);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Response response, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (ThirdPartyPaymentTransaction)transaction.TransactionObject;
            DateTime.TryParse(response.TransDate, out var ipgTransDate);

            transaction.RsCode = message.RsCode;

            transactionObject.IsSuccess = message.RsCode == (int)ResultCodeTypes.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transactionObject.ErrorCode = response.Result;
            transactionObject.SeqNumber = response.SeqNumber;
            transactionObject.ReferenceNumber = response.ReferenceNumber;
            transactionObject.TransDate = !string.IsNullOrEmpty(response.TransDate) ? ipgTransDate : (DateTime?)null;
            transactionObject.CompanyName = response.ResultData;
        }

        #endregion
    }
}
