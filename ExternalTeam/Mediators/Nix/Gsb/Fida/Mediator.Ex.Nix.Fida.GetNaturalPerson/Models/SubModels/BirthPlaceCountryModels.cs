using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels
{
    public class BirthPlaceCountryResponse
    {
        [JsonProperty("Id")]
        public long? Id { get; set; }

        [JsonProperty("Title")]
        public string Title { get; set; }
    }

    public class BirthPlaceCountryResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public static BirthPlaceCountryResult Create(BirthPlaceCountryResponse response)
        {
            if (response is null)
                return null;

            return new BirthPlaceCountryResult
            {
                Id = response.Id,
                Title = response.Title,
            };
        }
    }
}
