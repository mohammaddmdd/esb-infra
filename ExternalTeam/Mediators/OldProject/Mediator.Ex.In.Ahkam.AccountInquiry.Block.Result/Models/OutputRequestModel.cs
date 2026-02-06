using Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Enums;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Models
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

        internal static OutputRequest Create(InputRequest inputRequest, string depositNumber)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                Organization = inputRequest.Organization,
                LetterNumber = inputRequest.LetterNumber,
                DepositNumber = depositNumber,
                PersonType = inputRequest.PersonType,
                PersonCode = inputRequest.PersonCode,
                BlockAmounts = inputRequest.BlockAmounts,
                DeadlineDate = inputRequest.DeadlineDate,
                SwiftCode = inputRequest.SwiftCode,
                LetterTitle = inputRequest.LetterTitle,
                Haspassword = inputRequest.Haspassword,
                LetterCause = inputRequest.LetterCause,
                LetterDate = inputRequest.LetterDate,
                LetterReceiptDate = inputRequest.LetterReceiptDate,
                BlockPort = (Port)inputRequest.BlockPort,
                ContextImage = inputRequest.ContextImage,
                LetterContext = inputRequest.LetterContext,
                Password = inputRequest.Password,
                AccountNumber = inputRequest.AccountNumber,
                IsReal = inputRequest.IsReal
            };
        }
    }
}
