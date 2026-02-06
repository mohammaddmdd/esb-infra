using Mediator.Ex.In.Ahkam.AccountBlock.Order.Enums;

namespace Mediator.Ex.In.Ahkam.AccountBlock.Order.Models
{
    public class PureBlockAccount
    {
        public string SwiftCode { get; set; }
        public string LetterTitle { get; set; }
        public bool HasPassword { get; set; }
        public string LetterCause { get; set; }
        public string LetterDate { get; set; }
        public string LetterReceiptDate { get; set; }
        public string TransactionId { get; set; }
        public Port BlockPort { get; set; }
        public string LetterNumber { get; set; }
        public string LetterContext { get; set; }     
        public string DeadlineDate { get; set; }     
        public string ContextImage { get; set; }  
        public string Password { get; set; }   

        public static PureBlockAccount Set(string swiftCode, string letterTitle, bool hasPassword, string letterCause, string letterDate, string letterReciptDate, string letterNumber,
            string letterContext, string deadLineDate, string contextImage, string password)
        {
            return new PureBlockAccount
            {
                SwiftCode = swiftCode,
                LetterTitle = letterTitle,
                HasPassword = hasPassword,
                LetterCause = letterCause,
                LetterDate = letterDate,
                LetterReceiptDate = letterReciptDate,
                BlockPort = Port.Siagh,
                LetterNumber = letterNumber,
                LetterContext = letterContext,
                DeadlineDate = deadLineDate,
                ContextImage = contextImage,
                Password = password
            };
        }
    }
}
