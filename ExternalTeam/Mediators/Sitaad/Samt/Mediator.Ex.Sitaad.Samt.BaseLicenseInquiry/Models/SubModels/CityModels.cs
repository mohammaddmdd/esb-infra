using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    #region Response
    public class City
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("national_id")]
        public string NationalId { get; set; }
    }
    #endregion

    #region Result
    public class CityResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string NationalId { get; set; }

        public static CityResult Create(City city)
        {
            if (city is null)
                return null;

            return new CityResult 
            { 
                Id = city.Id,
                Title = city.Title,
                NationalId = city.NationalId 
            };
        }
    }
    #endregion
}
