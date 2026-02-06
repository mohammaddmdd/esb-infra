using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.AvailableInquiries.Models.SubModels
{
    public class StatusResponse
    {
        [JsonProperty("inquiryType")]
        public int? InquiryType { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class StatusResult
    {
        public int? InquiryType { get; set; }

        public int? Status { get; set; }

        public string Description { get; set; }

        public static StatusResult Create(StatusResponse statusResponse)
        {
            if (statusResponse is null)
                return null;
            return new StatusResult
            {
                Description = statusResponse.Description,
                Status = statusResponse.Status,
                InquiryType = statusResponse.InquiryType
            };
        }
    }
}
