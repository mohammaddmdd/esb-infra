using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Sepah.GetAccountSepah.Models
{
    public class ResponseModel
    {
        [JsonProperty(PropertyName = "result")]
        public List<Result> Result { get; set; }
        [JsonProperty(PropertyName = "oprDesc")]
        public string OprDesc { get; set; }
    }

    public class Result
    {
        public string Account { get; set; }
        public string Balance { get; set; }
        public string Iban { get; set; }
        public string Arz { get; set; }
        public string CustomerType { get; set; }
    }
}
