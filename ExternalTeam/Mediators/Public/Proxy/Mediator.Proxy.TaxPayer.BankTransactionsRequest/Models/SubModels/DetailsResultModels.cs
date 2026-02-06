using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels
{
    public class ResultDetails
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("fr")]
        public string Fr { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }

        [JsonProperty("nid")]
        public string Nid { get; set; }

        [JsonProperty("st")]
        public long? St { get; set; }

        [JsonProperty("dsc")]
        public List<DescriptionResult> Dsc { get; set; }

        public static ResultDetails CreateFailedResult(DataInputRequest dataInputRequest, Dictionary<long, string> detailsErrors)
        {
            if (dataInputRequest is null)
                return null;

            var dscResults = new List<DescriptionResult>();

            foreach (var item in detailsErrors)
                dscResults.Add(DescriptionResult.Create(item.Key, item.Value));

            return new ResultDetails
            {
                Id = dataInputRequest.Id,
                Fr = dataInputRequest.Fr,
                To = dataInputRequest.To,
                Nid = dataInputRequest.Nid,
                St = dscResults != null && dscResults.Any() ? 0 : 1,
                Dsc = dscResults
            };
        }

        public static ResultDetails CreateFailedRootData(Dictionary<long, string> rootErrors)
        {
            var dscResults = new List<DescriptionResult>();

            foreach (var item in rootErrors)
                dscResults.Add(DescriptionResult.Create(item.Key, item.Value));

            return new ResultDetails
            {
                Id = null,
                Fr = string.Empty,
                To = string.Empty,
                Nid = string.Empty,
                St = rootErrors != null && dscResults.Any() ? 0 : 1,
                Dsc = dscResults
            };
        }
    }
}
