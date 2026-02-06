using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class GetEstelamRiRequestEntry
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class GetEstelamRiRequestEntryResult
    {
        public string Key { get; set; }

        public string Value { get; set; }

        public static GetEstelamRiRequestEntryResult Set(GetEstelamRiRequestEntry requestEntry)
        {
            if (requestEntry is null)
                return null;

            return new GetEstelamRiRequestEntryResult
            {
                Key = requestEntry.Key,
                Value = requestEntry.Value,
            };
        }
    }
}
