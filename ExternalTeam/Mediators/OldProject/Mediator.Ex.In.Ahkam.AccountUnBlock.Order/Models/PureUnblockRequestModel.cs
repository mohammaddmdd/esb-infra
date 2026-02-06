using Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Enums;

namespace Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Models
{
    public class PureUnblockRequest
    {
        public string LetterReceiptDate { get; set; }

        public string LetterTitle { get; set; }

        public string LetterContext { get; set; }

        public string LetterDate { get; set; }

        public string DeadlineDate { get; set; }

        public string LetterCause { get; set; }

        public string ContextImage { get; set; }

        public string SwiftCode { get; set; }

        public decimal CanceledBlockAmounts { get; set; }

        public bool Haspassword { get; set; }

        public string Password { get; set; }

        public string TransactionId { get; set; }

        public Port UnblockPort { get; set; } = 0;

        public static PureUnblockRequest Set(string letterReceiptDate, string letterTitle, string letterContext
            , string letterDate, string deadlineDate, string letterCause, string contextImage, string swiftCode
            , bool hasPassword, string password)
        {
            return new PureUnblockRequest
            {
                LetterReceiptDate = letterReceiptDate,
                LetterTitle = letterTitle,
                LetterContext = letterContext,
                LetterDate = letterDate,
                DeadlineDate = deadlineDate,
                LetterCause = letterCause,
                ContextImage = contextImage,
                SwiftCode = swiftCode,
                Haspassword = hasPassword,
                Password = password,
                UnblockPort = Port.Siagh
            };
        }
    }
}