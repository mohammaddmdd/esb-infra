using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.BlockDepositWithdraw.Start.Models
{
    public class OutputRequest
    {
        public string TransactionId { get; set; }
        public string Iban { get; set; }
        public string OrganizationCode { get; set; }
        public string SubSystem { get; set; }
        public string BlockTypeCode { get; set; }
        public string DepositNumber { get; set; }
        public string LetterReceiptDate { get; set; }
        public string LetterTitle { get; set; }
        public string LetterContext { get; set; }
        public string LetterNumber { get; set; }
        public string LetterDate { get; set; }
        public string LetterDeadline { get; set; }
        public string LetterCauseCode { get; set; }
        public string Password { get; set; }
        public string LetterContextImage { get; set; }
        public string SwiftCode { get; set; }

        public static OutputRequest Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, string iban)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                TransactionId = inputRequest.TransactionId,
                Iban = iban,
                OrganizationCode = !string.IsNullOrEmpty(inputRequest.OrganizationCode) ? inputRequest.OrganizationCode : dispatcherMessage.ApiOptions["In-Core-OrganizationCode"],
                SubSystem = dispatcherMessage.ApiOptions["In-Core-SubSystemPhoenix"],
                BlockTypeCode = dispatcherMessage.StaticValues["In-Core-BlockTypeCode"].ToSafeString(),
                LetterReceiptDate = inputRequest.ReceiptDate,
                LetterTitle = inputRequest.Title,
                LetterContext = inputRequest.Context,
                LetterNumber = inputRequest.Number,
                LetterDate = inputRequest.Date,
                LetterDeadline = inputRequest.Deadline,
                LetterCauseCode = inputRequest.CauseCode,
                Password = inputRequest.BlockOrUnblockPassword,
                LetterContextImage = inputRequest.ContextImage,
                SwiftCode = inputRequest.SwiftCode,
            };
        }
    }
}
