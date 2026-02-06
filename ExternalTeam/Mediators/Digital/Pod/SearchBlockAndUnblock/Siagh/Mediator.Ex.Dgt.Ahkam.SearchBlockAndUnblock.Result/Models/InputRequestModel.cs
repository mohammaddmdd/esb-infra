namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models
{
    public class InputRequest
    {
        public string Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonType { get; set; }
        public string PersonCode { get; set; }
        public decimal? BlockAmount { get; set; }
        public string DueDate { get; set; }
        public bool IsReal { get; set; }
        public string TransactionId { get; set; }
        public string Port { get; set; }
        public string UserId { get; set; }
        public string Currency { get; set; }
        public string Type { get; set; }
        public string LetterTitle { get; set; }
        public string LetterDate { get; set; }
        public string LetterDescription { get; set; }
        public string BlockLetterCause { get; set; }
        public string LetterFileAddress { get; set; }
        public string SendSms { get; set; }
        public string Offset { get; set; }
        public string Size { get; set; }
        public string BlockLetterNumber { get; set; }
        public string Description { get; set; }
    }
}
