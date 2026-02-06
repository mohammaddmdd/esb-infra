using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseProductGroupSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("sharedAttributeCodes")]
        public List<string> SharedAttributeCodes { get; set; }
    }
}
