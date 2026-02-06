using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class OrganState
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("national_id")]
        public string NationalId { get; set; }

    }

    public class OrganStateResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string NationalId { get; set; }


        public static OrganStateResult Create(OrganState state)
        {
            if (state is null)
                return null;

            return new OrganStateResult
            {
                Id = state.Id,
                Title = state.Title,
                NationalId = state.NationalId,
            };
        }
    }
}
