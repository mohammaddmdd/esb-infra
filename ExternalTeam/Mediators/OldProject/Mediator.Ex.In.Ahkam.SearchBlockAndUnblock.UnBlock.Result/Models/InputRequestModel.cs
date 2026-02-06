using Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result.Enums;

namespace Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result.Models
{
    public class InputRequest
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
    }
}
