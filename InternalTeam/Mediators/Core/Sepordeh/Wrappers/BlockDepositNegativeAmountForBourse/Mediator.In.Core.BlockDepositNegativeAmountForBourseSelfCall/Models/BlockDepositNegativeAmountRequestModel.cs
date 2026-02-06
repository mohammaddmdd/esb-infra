using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.BlockDepositNegativeAmountForBourseSelfCall.Models
{
    public class BlockDepositNegativeAmountRequestModel
    {
        public string TransactionId { get; set; }
        public string DepositNumber { get; set; }
        public string LetterTitle { get; set; }
        public string SwiftCode { get; set; }
        public string LetterNumber { get; set; }
        public string States { get; set; }
        public string DeadlineDate { get; set; }
        public string BlockTypes { get; set; }
        public string LetterContext { get; set; }
        public decimal BlockAmounts { get; set; }
        public string LetterDate { get; set; }
        public string LetterReceiptDate { get; set; }
        public string ContextImage { get; set; }
        public string LetterCause { get; set; }
        public bool? Haspassword { get; set; }
        public string Password { get; set; }
        public bool MortgageService { get; set; }
        public string OrganizationCode { get; set; }
        public bool? HasInterest { get; set; }

        public static BlockDepositNegativeAmountRequestModel CreateRequest(DispatcherMessage dispatcherMessage,InputRequestModel inputRequestModel)
        {
            return new BlockDepositNegativeAmountRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                OrganizationCode = !string.IsNullOrEmpty(inputRequestModel.OrganizationCode) ? inputRequestModel.OrganizationCode : dispatcherMessage.ApiOptions["In-Core-OrganizationCode"],
                DepositNumber = inputRequestModel.DepositNumber,
                LetterTitle = inputRequestModel.LetterTitle,
                SwiftCode = inputRequestModel.SwiftCode,
                LetterNumber = inputRequestModel.LetterNumber,
                States = inputRequestModel.States,
                DeadlineDate = inputRequestModel.DeadlineDate,
                BlockTypes = inputRequestModel.BlockTypes,
                LetterContext = inputRequestModel.LetterContext,
                LetterDate = inputRequestModel.LetterDate,
                LetterReceiptDate = inputRequestModel.LetterReceiptDate,
                ContextImage = inputRequestModel.ContextImage,
                LetterCause = inputRequestModel.LetterCause,
                Haspassword = inputRequestModel.Haspassword,
                Password = inputRequestModel.Password,
                MortgageService = inputRequestModel.MortgageService,
                BlockAmounts = inputRequestModel.BlockAmounts,
                HasInterest = inputRequestModel.HasInterest
            };
        }
    }
}
