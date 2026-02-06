using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Bi.CardReports.Models.Responses;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Bi.CardReports.Models.Results
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultData> ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }


        public static Result UnsuccessResult(Message message)
        {
            if (message == null) return null;
            return new Result
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
        internal static Result Create(Message message, BillPaymentData[] billPayments)
        {
            if (message == null)
                return null;

            var result = GetResult(message);
            result.ResultData = BillPaymentResult.Create(billPayments);
            return result;
        }

        internal static Result Create(Message message, CardToAccountData[] cardToAccounts)
        {

            if (message == null)
                return null;

            var result = GetResult(message);
            result.ResultData = CardToAccountResult.Create(cardToAccounts);
            return result;
        }

        internal static Result Create(Message message, CardToCardData[] cardToCards)
        {

            if (message == null)
                return null;

            var result = GetResult(message);
            result.ResultData = CardToCardResult.Create(cardToCards);
            return result;
        }

        internal static Result Create(Message message, ChargeData[] charges)
        {

            if (message == null)
                return null;

            var result = GetResult(message);
              result.ResultData = ChargeResult.Create(charges);
            return result;
        }

        internal static Result Create(Message message, DirectChargeData[] directCharges)
        {

            if (message == null)
                return null;

            var result = GetResult(message);
            result.ResultData = DirectChargeResult.Create(directCharges);
            return result;
        }


        private static Result GetResult(Message message)
        {
            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }

    }


}
