
namespace Mediator.In.Core.BlockDepositAmount.Order.Models
{
    public class DigitalInputRequestModel
    {
        public string TransactionId { get; set; }
        public string Iban { get; set; }
        public int? Organization { get; set; }
        public string Currency { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public string LetterTitle { get; set; }
        public string Number { get; set; }
        public string LetterDate { get; set; }
        public string LetterDescription { get; set; }
        public string BlockLetterCause { get; set; }
        public string LetterFileAddress { get; set; }
        public string DueDate { get; set; }
        public string Port { get; set; }
        public long? TrackingCode { get; set; }


    }
}
