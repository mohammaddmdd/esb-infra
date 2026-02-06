using Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result.Enums;

namespace Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result.Models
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

        public static OutputRequest Create(InputRequest inputRequest, string transactionId, decimal canceledBlockAmounts)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                DepositNumber = inputRequest.DepositNumber,
                AccountNumber = inputRequest.AccountNumber,
                LetterReceiptDate = inputRequest.LetterReceiptDate,
                LetterTitle = inputRequest.LetterTitle,
                LetterContext = inputRequest.LetterContext,
                LetterNumber = inputRequest.LetterNumber,
                LetterDate = inputRequest.LetterDate,
                DeadlineDate = inputRequest.DeadlineDate,
                LetterCause = inputRequest.LetterCause,
                ContextImage = inputRequest.ContextImage,
                SwiftCode = inputRequest.SwiftCode,
                CanceledBlockAmounts = canceledBlockAmounts,
                Haspassword = inputRequest.Haspassword,
                Password = inputRequest.Password,
                UnblockPort = inputRequest.UnblockPort,
                PersonType = inputRequest.PersonType,
                PersonCode = inputRequest.PersonCode,
                BlockLetterNumber = inputRequest.BlockLetterNumber,
                IsReal = inputRequest.IsReal,
                TransactionId = transactionId,
                Organization = inputRequest.Organization,
            };
        }
    }
}
