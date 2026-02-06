using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class CountryResponse
    {
        [JsonProperty("Id")]
        public long? Id { get; set; }

        [JsonProperty("Persianname")]
        public string PersianName { get; set; }
    }

    public class CountryResult
    {
        public long? Id { get; set; }

        public string PersianName { get; set; }

        public static CountryResult Create(CountryResponse country)
        {
            if (country is null)
                return null;

            return new CountryResult
            {
                Id = country.Id,
                PersianName = country.PersianName
            };
        }
    }
}
