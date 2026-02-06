namespace Test.Unit.Mediators.Ipg.GetCardInformation.Models
{
    public class InputRequestTest
    {
        public string DestinationCardNumber { get; set; }
        public string ClientUserAgent { get; set; }
        public string ClientDeviceId { get; set; }
        public string ClientPlatform { get; set; }        
        public string ClientMobileNumber { get; set; }
        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }        
        public string SourceCardNumber { get; set; }
        public string Pin2 { get; set; }
        public string Cvv2 { get; set; }
        public string ExpireMonth { get; set; }
        public string ExpireYear { get; set; }
        public int Amount { get; set; }
        public int Terminal { get; set; }
        public string AppName { get; set; }
        public string ClientEmail { get; set; }        
        public string ClientIP { get; set; }
        public ulong LoadCard { get; set; }
        public string TransactionId { get; set; }
    }
}
