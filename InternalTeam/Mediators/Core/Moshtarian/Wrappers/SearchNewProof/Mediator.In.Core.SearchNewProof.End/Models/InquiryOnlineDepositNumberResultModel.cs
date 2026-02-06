using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchNewProof.End.Models
{
    public class InquiryOnlineDepositNumberResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultInquiryOnline> ResultData { get; set; }
        
    }
    public class ResultInquiryOnline
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string DepositTypeNumber { get; set; }
        
    }
}