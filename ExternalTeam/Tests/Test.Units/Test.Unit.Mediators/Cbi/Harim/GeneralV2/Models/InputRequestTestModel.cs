namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2.Models
{
    public class InputRequestTest
    {
        public string CardNumber { get; set; }
        public string Amount { get; set; }
        public string TerminalTypeCode { get; set; }
        public string Action { get; set; }
        public string MerchantId { get; set; }
        public string MerchantName { get; set; }
        public string CardAcceptorUrl { get; set; }
        public string CardAcceptorEmail { get; set; }
        public string AcceptorTerminalId { get; set; }
        public string OtpRequesterId { get; set; }
        public string PayeeCard { get; set; }
        public string CardAcceptorName { get; set; }
        public string Acquire { get; set; }
        public bool SendSMS { get; set; } = true;
        public int? GetOtpType { get; set; }
        public string CardAcceptorTel { get; set; }
    }
}
