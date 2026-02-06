namespace Mediator.Harim.General.Models
{
    public class InputRequest
    {
        public string CardNumber { get; set; }
        public string Amount { get; set; }
        public string TerminalTypeCode { get; set; }
        public string Action { get; set; }
        public string MerchantId { get; set; }
        public string MerchantName { get; set; }
        public string CardAcceptorUrl { get; set; }
        public string CardAcceptorEmail { get; set; }
        public bool SendSMS { get; set; } = true;
        public int? PinType { get; set; }
        public int? GetOtpType { get; set; }
    }
}
