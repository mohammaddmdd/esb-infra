using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Models.SubModels
{    
    public class DescriptionResult
    {
        [JsonProperty("mid")]
        public long? mid { get; set; }

        [JsonProperty("msg")]
        public string msg { get; set; }
    }
}
