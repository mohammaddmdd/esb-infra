using System.Xml.Serialization;

namespace SoapToRestSample
{
    public class GetCardInformationByClientInfo
    {
        public string destinationCardNumber { get; set; }
        public string clientUserAgent { get; set; }
        public string clientDeviceId { get; set; }
        public string clientPlatform { get; set; }
        public string clientMobileNumber { get; set; }
        public int merchantCode { get; set; }
        public int terminalCode { get; set; }
        public string sourceCardNumber { get; set; }
        public string pin2 { get; set; }
        public string cvv2 { get; set; }
        public int expireMonth { get; set; }
        public int expireYear { get; set; }
        public int amount { get; set; }
        public string terminal { get; set; }
        public string appName { get; set; }
        public string clientEmail { get; set; }
        public string clientIP { get; set; }
        public ulong loadCard { get; set; }
        public string transactionId { get; set; }
    }
}


