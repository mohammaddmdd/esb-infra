using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Shaparak.ValidateTransferCardToCardReverseRequest
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestJson = dispatcherMessage.GetExtraValue<string>("TransferCardTransactionResponse");
            var requestItem = requestJson.JsonDeserialize<BTMResponse>();
            var errorList = new List<Errors>();
            int status = 2;
            if (requestItem.IsSuccess)
            {
                var reverseTransferCardToCardTransaction = requestItem.ResultData.FirstOrDefault(x => x.DataKind == 2005 && x.IsSuccess);
                if (reverseTransferCardToCardTransaction != null)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1735);
                    FillErrorObject(errorList, 19, message.EnMessage, "orginalTransaction");
                }
                else
                {
                    var cardToCardTransaction = requestItem.ResultData.FirstOrDefault(x => x.DataKind == 1005);
                    if (cardToCardTransaction.State == TransactionState.InProgress)                    
                        status = 0;                 
                    else
                    {
                        var registrationDate = dispatcherMessage.GetExtraValue<DateTime>("ShaparakRegistrationDate");
                        if (!IsValidRegistrationDate(registrationDate, cardToCardTransaction.RegistrationDate))
                            FillErrorObject(errorList, 4, "Invalid data", "registrationDate");

                        var amount = dispatcherMessage.GetExtraValue<string>("ShaparakAmount");
                        if (!string.IsNullOrEmpty(amount))
                            if (cardToCardTransaction.Amount != Convert.ToInt64(amount))
                                FillErrorObject(errorList, 4, "Invalid data", "amount");
                    }
                }
            }
            else
                FillErrorObject(errorList, 6, "Not found", "orginalTransaction");

            if (errorList.Count > 0)
            {
                dispatcherMessage.EndPointResponse = new ShaparakResponse
                {
                    status = status,
                    errors = errorList
                }.ToJson(); ;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            else
                dispatcherMessage.IsPreMediationStep = true;

            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethods

        private static void FillErrorObject(List<Errors> errorList, int errorCode, string message, string referenceName)
        {
            errorList.Add(new Errors
            {
                errorCode = errorCode,
                errorDescription = message,
                extraData = "",
                originalValue = "",
                referenceName = referenceName
            });
        }

        private bool IsValidRegistrationDate(DateTime? cardtocardRegistrationDate, DateTime? getCardInformationRegistrationDate)
        {
            if (cardtocardRegistrationDate.Value.Date == getCardInformationRegistrationDate.Value.Date)
                return true;
            else if (cardtocardRegistrationDate.Value.Date > getCardInformationRegistrationDate.Value.Date)
                return cardtocardRegistrationDate.Value.Subtract(getCardInformationRegistrationDate.Value).TotalHours < 2;

            return false;
        }

        #endregion
    }
}