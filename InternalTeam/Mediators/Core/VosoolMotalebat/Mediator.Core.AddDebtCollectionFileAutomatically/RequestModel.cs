using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Core.AddDebtCollectionFileAutomatically
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DcFileTypeCode { get; set; }
        public string LegalProcessingBranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CurrencyCode { get; set; }

        public long? CurrencyRateTableId { get; set; }
        public string CurrencyRateCode { get; set; }
        public decimal? CurrencyRate { get; set; }
        public List<LoanFile> LoanFile { get; set; }
        public List<string> GuaranteeFileNumber { get; set; }
        public List<string> CreditCardFileNumber { get; set; }
        public List<string> LetterOfCreditFileNumber { get; set; }


    }

    public class LoanFile
    {
        public string LoanFileNumber { get; set; }
        public string LoanFileSanctionSerial { get; set; }

    }
}
