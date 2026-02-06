using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Models.SubModels
{
    public class ResultDetail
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

        public static ResultDetail Create(DataInputRequest dataInputRequest)
        {
            if (dataInputRequest is null)
                return null;

            return new ResultDetail
            {
                Id = dataInputRequest.Id != null ? dataInputRequest.Id : null,
                Fr = !string.IsNullOrWhiteSpace(dataInputRequest.FromDate) ? dataInputRequest.FromDate : string.Empty,
                To = !string.IsNullOrWhiteSpace(dataInputRequest.ToDate) ? dataInputRequest.ToDate : string.Empty,
                Nid = !string.IsNullOrWhiteSpace(dataInputRequest.NationalId) ? dataInputRequest.NationalId : string.Empty,
                St = dataInputRequest.DescriptionResults != null && dataInputRequest.DescriptionResults.Any() ? 0 : 1,
                Dsc = dataInputRequest.DescriptionResults != null && dataInputRequest.DescriptionResults.Any() ? dataInputRequest.DescriptionResults : new List<DescriptionResult>()
            };
        }
    }
}
