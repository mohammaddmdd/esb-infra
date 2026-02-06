

namespace Mediator.In.Core.BlockDepositAmount.Order.Models
{
    public class PhoenixInputRequestModel
    {
   
            public string TransactionId { get; set; }
            public string Iban { get; set; }
            public string SwiftCode { get; set; }
            public string OrganizationCode { get; set; }
            public string BlockAmount { get; set; }
            public string Password { get; set; }
            public string LetterNumber { get; set; }
            public string LetterTitle { get; set; }
            public string LetterContext { get; set; }
            public string LetterCauseCode { get; set; }
            public string LetterDate { get; set; }
            public string LetterReceiptDate { get; set; }
            public string LetterDeadline { get; set; }
            public bool HasInterest { get; set; }
            public string Port { get; set; } = "Pure";
            public string DueDate { get; set; }
            public string LetterFileAddress { get; set; }
        
    }
}
