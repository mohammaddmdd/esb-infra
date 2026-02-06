namespace Mediator.Harim.General.v2.Mock
{
    public class HarimInputData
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
        public bool SendSMS { get; set; } = true;

    }
}
