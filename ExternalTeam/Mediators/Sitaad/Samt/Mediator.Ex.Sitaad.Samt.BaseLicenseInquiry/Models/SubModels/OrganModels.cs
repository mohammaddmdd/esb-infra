using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    #region Response
    public class Organ
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("national_code")]
        public string NationalCode { get; set; }

        [JsonProperty("type")]
        public long? Type { get; set; }

        [JsonProperty("city")]
        public City City { get; set; }

        [JsonProperty("state")]
        public OrganState State { get; set; }

    }
    #endregion

    #region Result
    public class OrganResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string NationalCode { get; set; }

        public long? Type { get; set; }

        public CityResult City { get; set; }

        public OrganStateResult State { get; set; }


        public static OrganResult Create(Organ organ)
        {
            if (organ is null)
                return null;

            return new OrganResult
            {
                Id = organ.Id,
                Title = organ.Title,
                NationalCode = organ.NationalCode,
                Type = organ.Type,
                City = CityResult.Create(organ.City),
                State = OrganStateResult.Create(organ.State)
            };

        }
    }
    #endregion
}
