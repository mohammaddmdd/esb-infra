using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.Cartable.Models.SubModels
{
    public class ChequeOwnerResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int? IdType { get; set; }

    }

    public class AccountOwnerResult
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int? IdType { get; set; }

        public static AccountOwnerResult Set(ChequeOwnerResponse response)
        {
            if (response is null)
                return null;

            return new AccountOwnerResult
            {
                Name = response.Name,
                IdCode = response.IdCode,
                IdType = response.IdType
            };
        }
    }
}
