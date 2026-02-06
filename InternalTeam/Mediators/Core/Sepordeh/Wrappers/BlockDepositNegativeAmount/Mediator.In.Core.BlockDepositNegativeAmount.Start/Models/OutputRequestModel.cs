using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.Core.BlockDepositNegativeAmount.Start.Models
{
    public class OutputRequest
    {
        public string TransactionId { get; set; }
        public string Iban { get; set; }
        public string SwiftCode { get; set; }
        public string OrganizationCode { get; set; }
        public string MortgageBlockAmount { get; set; }
        public string Password { get; set; }
        public string LetterNumber { get; set; }
        public string LetterTitle { get; set; }
        public string LetterContext { get; set; }
        public string LetterCauseCode { get; set; }
        public string LetterDate { get; set; }
        public string LetterReceiptDate { get; set; }
        public string LetterDeadline { get; set; }
        public string LetterContextImage { get; set; }
        public bool? HasInterest { get; set; }


        public static OutputRequest Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, string iban)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                TransactionId = inputRequest.TransactionId,
                Iban = iban,
                SwiftCode = inputRequest.SwiftCode,
                OrganizationCode = !string.IsNullOrEmpty(inputRequest.OrganizationCode) ? inputRequest.OrganizationCode : dispatcherMessage.Client.OrganizationCodes.FirstOrDefault(),
                MortgageBlockAmount = inputRequest.BlockAmounts.ToSafeString(),
                Password = inputRequest.Password,
                LetterNumber = inputRequest.LetterNumber,
                LetterTitle = inputRequest.LetterTitle,
                LetterContext = inputRequest.LetterContext,
                LetterCauseCode = inputRequest.LetterCause,
                LetterDate = inputRequest.LetterDate,
                LetterReceiptDate = inputRequest.LetterReceiptDate,
                LetterDeadline = inputRequest.DeadlineDate,
                LetterContextImage = inputRequest.ContextImage,
                HasInterest = inputRequest.HasInterest,
            };
        }
    }
}
