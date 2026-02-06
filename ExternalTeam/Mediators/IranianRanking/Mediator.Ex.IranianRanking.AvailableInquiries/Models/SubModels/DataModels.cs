using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.AvailableInquiries.Models.SubModels
{
    public class DataResponse
    {
        [JsonProperty("statuses")]
        public List<StatusResponse> Statuses { get; set; }
    }
}
