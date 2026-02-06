using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels
{
    public class NationalityResponse
    {
        [JsonProperty("Id")]
        public long? Id { get; set; }

        [JsonProperty("Title")]
        public string Title { get; set; }
    }

    public class NationalityResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public static NationalityResult Create(NationalityResponse response)
        {
            if (response is null)
                return null;

            return new NationalityResult
            {
                Id = response.Id,
                Title = response.Title,
            };
        }
    }
}
