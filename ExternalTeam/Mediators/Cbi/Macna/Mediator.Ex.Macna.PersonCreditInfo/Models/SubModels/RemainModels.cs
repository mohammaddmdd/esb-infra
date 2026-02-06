using Newtonsoft.Json;

namespace Mediator.Ex.Macna.PersonCreditInfo.Models.SubModels
{
    public class RemainResponse
    {
        [JsonProperty("bank")]
        public long? Bank { get; set; }

        [JsonProperty("iran")]
        public long? Iran { get; set; }

        [JsonProperty("yara")]
        public long? Yara { get; set; }
    }

    public class RemainResult
    {
        public long? Bank { get; set; }

        public long? Iran { get; set; }

        public long? Yara { get; set; }

        public static RemainResult Set(RemainResponse response)
        {
            if (response is null)
                return null;

            return new RemainResult
            {
                Bank = response.Bank,
                Iran = response.Iran,
                Yara = response.Yara
            };
        }
    }
}
