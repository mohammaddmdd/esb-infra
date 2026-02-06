using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class HolderResponseTest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int? IdType { get; set; }
    }

    public class HolderResultTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int? IdType { get; set; }

        public static HolderResultTest Set(HolderResponseTest holderResponse)
        {
            if (holderResponse == null) return null;

            return new HolderResultTest
            {
                Name = holderResponse.Name,
                IdCode = holderResponse.IdCode,
                IdType = holderResponse.IdType
            };
        }
    }
}
