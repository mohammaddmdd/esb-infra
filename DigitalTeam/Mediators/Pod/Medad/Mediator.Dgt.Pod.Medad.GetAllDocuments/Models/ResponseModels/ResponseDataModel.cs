using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResponseModels
{
    public class ResponseData
    {

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("currentPage")]
        public long? CurrentPage { get; set; }

        [JsonProperty("totalPages")]
        public long? TotalPages { get; set; }

        [JsonProperty("nextPage")]
        public long? NextPage { get; set; }

        [JsonProperty("previousPage")]
        public long? PreviousPage { get; set; }

        [JsonProperty("items")]
        public List<ResponseItem> Items { get; set; }


    }
}
