
using Newtonsoft.Json;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class Rootobject
    {
        public string CardNumber { get; set; }
        public string Amount { get; set; }
        public string TerminalTypeCode { get; set; }
        //public string Action { get; set; }
        public string PrCode { get; set; }
        public string CardAcceptorUrl { get; set; }
        public string CardAcceptorEmail { get; set; }
        public string CardAcceptorTel { get; set; }
        public string AcceptorTerminalId { get; set; }
        public string OtpRequesterId { get; set; }
        public string PayeeCard { get; set; }
        public string CardAcceptorName { get; set; }


        public string Trace { get; set; }
        //public string CorrelationId { get; set; }
        public string Acquire { get; set; }
        //public string PrCode { get; set; }
        public string Mcc { get; set; }
        public string CardAcceptorId { get; set; }
    }
    public class SahandObject
    {
        [JsonProperty("trace")]
        public int Trace { get; set; }

        [JsonProperty("pan")]
        public long Pan { get; set; }

        [JsonProperty("cvv2")]
        public int Cvv2 { get; set; }

        [JsonProperty("expireDate")]
        public int ExpireDate { get; set; }

        [JsonProperty("artWork")]
        public string ArtWork { get; set; }

        [JsonProperty("IranianPAR")]
        public string IranianPar { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("fristName")]
        public string FristName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }
    }
}
