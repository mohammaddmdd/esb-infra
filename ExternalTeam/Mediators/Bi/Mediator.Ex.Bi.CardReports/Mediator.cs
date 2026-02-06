using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Bi.CardReports.Models;
using Mediator.Ex.Bi.CardReports.Shared;
using Mediator.Ex.Bi.CardReports.Helpers;
using Mediator.Ex.Bi.CardReports.Models.Results;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Bi.CardReports.Models.Responses;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Bi.CardReports
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var outputRequest = OutputRequest.Create(inputRequest);

                var actions = dispatcherMessage.StaticValues[CardReportConsts.ApiOptionsActionsKey]?.SplitString(",")
                   ?.Select(map => map.SplitString(":"))
                   ?.ToDictionary(key => key[0], value => value[1]);

                if (!actions.TryGetValue($"{CardReportConsts.ActionKey}-{inputRequest.Action}", out var actionValue) || string.IsNullOrWhiteSpace(actionValue))
                    throw new MediatorException(
                        CardReportConsts.WrongInputParameters,
                        (int)RsCodeType.WrongInputParameters,
                        new List<ErrorItemWithValue> { CommonHelpers.GetErrorItem((int)RsCodeType.InvalidTransactionType, CardReportConsts.Action, inputRequest.Action) }
                        );
                dispatcherMessage.SetExtraValue(CardReportConsts.ActionType, inputRequest.Action);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = CardReportConsts.JsonContentType;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.EndPointModel.EndPointUri =
                string.Concat(
                    dispatcherMessage.GetEndPoint(),
                    $"{CardReportConsts.Key}:{dispatcherMessage.ApiOptions[CardReportConsts.CardReprtToken]}/{actionValue}"
                );
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsNullOrEmpty", (int)RsCodeType.UnknownError);

                Result result;
                var transactionType = dispatcherMessage.GetExtraValue<string>(CardReportConsts.ActionType);
                var response = ResponseDetector(dispatcherMessage, transactionType.ToSafeInt());


                if (response == null || !response.Any())
                {
                    result = Result.UnsuccessResult(await requestManager.GetResultMessageByRsCode((int)RsCodeType.TransactionNotFound));
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                    switch(response)
                    {
                        case ChargeData[] charge: { result = Result.Create(message, charge); break; }
                        case CardToCardData[] cardToCard: { result = Result.Create(message, cardToCard); break; }
                        case BillPaymentData[] billPayment: { result = Result.Create(message, billPayment); break; }
                        case DirectChargeData[] directCharge: { result = Result.Create(message, directCharge); break; }
                        case CardToAccountData[] cardToAccount: { result = Result.Create(message, cardToAccount); break; }
                        default: { throw new MediatorException(RsCodeType.InvalidTransactionType.ToString(), (int)RsCodeType.InvalidTransactionType); }
                    }                   
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = CardReportConsts.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private Response[] ResponseDetector(DispatcherMessage dispatcherMessage, int transactionType)
        {
            return transactionType switch
            {
                (int)TransactionTypes.Charge => dispatcherMessage.EndPointResponse?.JsonDeserialize<ChargeResponse>().Charges,
                (int)TransactionTypes.CardToCard => dispatcherMessage.EndPointResponse?.JsonDeserialize<CardToCardResponse>().CardToCards,
                (int)TransactionTypes.BillPayment => dispatcherMessage.EndPointResponse?.JsonDeserialize<BillPaymentResponse>().BillPayments,
                (int)TransactionTypes.DirectCharge => dispatcherMessage.EndPointResponse?.JsonDeserialize<DirectChargeResponse>().DirectCharges,
                (int)TransactionTypes.CardToAccount => dispatcherMessage.EndPointResponse?.JsonDeserialize<CardToAccountResponse>().CardToAccounts,
                _ => throw new MediatorException(RsCodeType.InvalidTransactionType.ToString(), (int)RsCodeType.InvalidTransactionType)
            };            
        }
        #endregion
    }
}
