using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models
{
    public class OutputRequest
    {
        [JsonProperty("_body")]
        public List<BodyData> Body { get; set; }

        public static OutputRequest Create(List<InputRequest> inputRequest)
        {
            if (inputRequest is null || !inputRequest.Any())
                return null;

            return new OutputRequest
            {
                Body = inputRequest.Select(BodyData.Create).ToList()
            };
        }
    }
}
