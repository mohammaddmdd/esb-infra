using Mediator.Ex.In.Ahkam.AccountBlock.Order.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.In.Ahkam.AccountBlock.Order.Models
{
    public class OutputRequest
    {
        public string AccountNumber { get; set; }
        public string Password { get; set; }
        public int? Organization { get; set; }
        public string LetterNumber { get; set; }
        public string DepositNumber { get; set; }
        public int? PersonType { get; set; }
        public string PersonCode { get; set; }
        public decimal BlockAmounts { get; set; }
        public string DeadlineDate { get; set; }
        public bool? IsReal { get; set; }
        public string SwiftCode { get; set; }
        public string LetterTitle { get; set; }
        public bool Haspassword { get; set; }
        public string LetterCause { get; set; }
        public string LetterDate { get; set; }
        public string LetterReceiptDate { get; set; }
        public string TransactionId { get; set; }
        public Port BlockPort { get; set; } = 0;
        public string LetterContext { get; set; }
        public string ContextImage { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, PureBlockAccount pureBlockAccount)
        {
            if (inputRequest == null || pureBlockAccount == null) return null;

            return new OutputRequest
            {
                Organization = inputRequest.Organization.ToSafeInt(),
                LetterNumber = inputRequest.LetterNumber,
                DepositNumber = inputRequest.AccountNumber,
                PersonType = inputRequest.PersonType.ToSafeInt(),
                PersonCode = inputRequest.PersonCode,
                BlockAmounts = inputRequest.BlockAmount.Value,
                DeadlineDate = inputRequest.DueDate,
                IsReal = inputRequest.IsReal,
                AccountNumber = inputRequest.AccountNumber,
                SwiftCode = pureBlockAccount.SwiftCode,
                LetterTitle = pureBlockAccount.LetterTitle,
                Haspassword = pureBlockAccount.HasPassword,
                LetterCause = pureBlockAccount.LetterCause,
                LetterDate = pureBlockAccount.LetterDate,
                LetterReceiptDate = pureBlockAccount.LetterReceiptDate,
                TransactionId = pureBlockAccount.TransactionId,
                BlockPort = pureBlockAccount.BlockPort,
                LetterContext = pureBlockAccount.LetterContext,
                ContextImage = pureBlockAccount.ContextImage,
                Password = pureBlockAccount.Password
            };
        }
    }
}
