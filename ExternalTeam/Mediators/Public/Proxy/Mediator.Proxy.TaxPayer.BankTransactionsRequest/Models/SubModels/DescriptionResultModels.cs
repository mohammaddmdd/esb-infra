using Newtonsoft.Json;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels
{
    public class DescriptionResult
    {
        [JsonProperty("mid")]
        public long? Mid { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        public static DescriptionResult Create(long key, string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return null;

            return new DescriptionResult
            {
                Mid = key,
                Msg = data
            };
        }
    }
}
