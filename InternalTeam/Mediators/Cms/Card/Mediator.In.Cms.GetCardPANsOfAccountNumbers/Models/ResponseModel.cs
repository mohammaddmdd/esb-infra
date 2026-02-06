using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Models
{
    public class ResponseModel
    {
        [JsonProperty("serviceRsCode")]
        public string ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("cardPANsOfAccountNumberVOs")]
        public List<CardPansOfAccountNumber> CardPANsOfAccountNumbers { get; set; }

        [JsonProperty("rsCode")]
        public string RsCode { get; set; }

        [JsonProperty("coreRSCode")]
        public string CoreRSCode { get; set; }

        [JsonProperty("inputData")]
        public string InputData { get; set; }
    }

    public class CardPansOfAccountNumber
    {
        [JsonProperty("cardPANs")]
        public List<string> CardPANs { get; set; }

        [JsonProperty("mainAccountNumber")]
        public string MainAccountNumber { get; set; }

        public string IbanNumber { get; set; }
    }
}