using Newtonsoft.Json;


namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class State
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("national_id")]
        public string NationalId { get; set; }

        [JsonProperty("fuel_types")]
        public List<long> FuelTypes { get; set; }

        [JsonProperty("fuel_type")]
        public string FuelType { get; set; }
    }

    public class StateResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string NationalId { get; set; }

        public List<long> FuelTypes { get; set; }

        public string FuelType { get; set; }

        public static StateResult Create(State state)
        {
            if (state is null)
                return null;

            return new StateResult
            {
                Id = state.Id,
                Title = state.Title,
                NationalId = state.NationalId,
                FuelTypes = state.FuelTypes,
                FuelType = state.FuelType
            };
        }
    }
}
