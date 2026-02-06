using Mediator.Ex.In.Ahkam.AccountInquiry.Unblock.Result.Enums;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Unblock.Result.Models
{
    public class OutputRequest
    {
        public string DepositNumber { get; set; }

        public string AccountNumber { get; set; }

        public string LetterReceiptDate { get; set; }

        public string LetterTitle { get; set; }

        public string LetterContext { get; set; }

        public string LetterNumber { get; set; }

        public string LetterDate { get; set; }

        public string DeadlineDate { get; set; }

        public string LetterCause { get; set; }

        public string ContextImage { get; set; }

        public string SwiftCode { get; set; }

        public decimal CanceledBlockAmounts { get; set; }

        public bool Haspassword { get; set; }

        public string Password { get; set; }

        public Port UnblockPort { get; set; } = 0;

        public int? PersonType { get; set; }

        public int? Organization { get; set; }

        public string PersonCode { get; set; }

        public string BlockLetterNumber { get; set; }

        public string TransactionId { get; set; }

        public bool IsReal { get; set; }


        public static OutputRequest Create(InputRequest inputRequest, string depositNumber)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Organization = inputRequest.Organization,
                LetterNumber = inputRequest.LetterNumber,
                DepositNumber = depositNumber,
                AccountNumber = inputRequest.AccountNumber,
                LetterReceiptDate = inputRequest.LetterReceiptDate,
                LetterTitle = inputRequest.LetterTitle,
                LetterDate = inputRequest.LetterDate,
                LetterCause = inputRequest.LetterCause,
                SwiftCode = inputRequest.SwiftCode,
                BlockLetterNumber = inputRequest.BlockLetterNumber,
                CanceledBlockAmounts = inputRequest.CanceledBlockAmounts,
                PersonType = inputRequest.PersonType,
                PersonCode = inputRequest.PersonCode,
                Haspassword = inputRequest.Haspassword,
                DeadlineDate = inputRequest.DeadlineDate,
                ContextImage = inputRequest.ContextImage,
                LetterContext = inputRequest.LetterContext,
                Password = inputRequest.Password,
                IsReal = inputRequest.IsReal,
                UnblockPort = inputRequest.UnblockPort,
            };
        }
    }
}


