using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.SatnaTransferRequest.End.Models;
using Mediator.Shaparak.SatnaTransferRequest.End.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Shaparak.SatnaTransferRequest.End.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.SatnaTransferRequest.End.Models.SubModels;

namespace Mediator.Shaparak.SatnaTransferRequest.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.SatnaTransferRequest}")?.JsonDeserialize<InputRequest>();
                Result result;

                long registrationDate;
                var registerDate = dispatcherMessage.GetExtraValue<string>(MediatorConst.RegisterDate);

                if (!string.IsNullOrWhiteSpace(registerDate))                
                    registrationDate = CommonHelper.GetTotalMillisecondTransactionDate(Convert.ToDateTime(registerDate).ToUniversalTime());                
                else
                    registrationDate = dispatcherMessage.GetExtraValue<long>(MediatorConst.ShaparakRegistrationDate);

                if (inputRequest?.RsCode == (int)RsCodeType.SuccessResult)
                    result = Result.Set(0, dispatcherMessage.GetExtraValue<string>(MediatorConst.ShaparakTrackingNumber), inputRequest.UserReferenceNumber, registrationDate);
                else
                {
                    result = await SetUnsuccessResult(requestManager, dispatcherMessage, inputRequest, registrationDate);
                    UpdateTransaction(dispatcherMessage, result.errors);
                }

                var resultList = new List<object> { result };
                dispatcherMessage.EndPointResponse = resultList.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }

        private static void UpdateTransaction(IDispatcherMessage dispatcherMessage, List<Error> errors)
        {
            if (dispatcherMessage.Transactions != null && dispatcherMessage.Transactions.Any())
            {
                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (SatnaTransaction)transaction.TransactionObject;
                transactionObject.Error = errors.ToSafeJson();                
            }
        }

        private static async Task<Result> SetUnsuccessResult(IRequestManager requestManager, DispatcherMessage dispatcherMessage, InputRequest inputRequest, long registrationDate)
        {
            var trackingNumber = dispatcherMessage.GetExtraValue<string>(MediatorConst.ShaparakTrackingNumber);

            if (inputRequest != null || dispatcherMessage.StatusCode != HttpStatusCode.RequestTimeout)
            {
                var errorDescription = dispatcherMessage.GetExtraValue<string>(MediatorConst.EnglishMessage);
                if (inputRequest.RsCode == (int)RsCodeType.InvalidTransferMoneyAmount)
                {
                    var systemErrorMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidTransferMoneyAmount);
                    errorDescription = systemErrorMessage.EnMessage;
                }
                var extraData = inputRequest.Message;
                return FillErrorObject(0, errorDescription, trackingNumber, registrationDate, extraData);
            }

            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.ProblemAnswering);
            return FillErrorObject(11, message.EnMessage, trackingNumber, registrationDate, message.FaMessage);
        }

        private static Result FillErrorObject(int errorCode, string errorDescription, string trackingNumber, long registrationDate, string extraData)
        {
            var errors = new List<Error> { Error.Set(errorCode, errorDescription, extraData) };
            return Result.Set(3, trackingNumber, registrationDate, errors);
        }
    }
}