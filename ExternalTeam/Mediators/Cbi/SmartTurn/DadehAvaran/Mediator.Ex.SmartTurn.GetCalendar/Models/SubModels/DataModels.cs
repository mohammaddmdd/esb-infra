using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SmartTurn.GetCalendar.Models.SubModels
{
    public class DataResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }

        [JsonProperty("centerId")]
        public long? CenterId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("serviceId")]
        public string ServiceId { get; set; }

        [JsonProperty("dateId")]
        public long? DateId { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("timeFrom")]
        public string TimeFrom { get; set; }

        [JsonProperty("timeTo")]
        public string TimeTo { get; set; }

        [JsonProperty("capacity")]
        public long? Capacity { get; set; }

        [JsonProperty("remain")]
        public long? Remain { get; set; }
    }

    public class DataResult
    {
        public string Name { get; set; }

        public bool? IsActive { get; set; }

        public string CenterId { get; set; }

        public string Description { get; set; }

        public string ServiceId { get; set; }

        public long? DateId { get; set; }

        public string Date { get; set; }

        public string TimeFrom { get; set; }

        public string TimeTo { get; set; }

        public long? Capacity { get; set; }

        public long? Remain { get; set; }

        public static DataResult Set(DataResponse model)
        {
            if (model is null) 
                return null;

            return new DataResult
            {
                Name = model.Name,
                IsActive = model.IsActive,
                Capacity = model.Capacity,
                Remain = model.Remain,
                CenterId = model.CenterId.ToSafeString(),
                Description = model.Description,
                ServiceId = model.ServiceId,
                DateId = model.DateId,
                TimeFrom = model.TimeFrom,
                TimeTo = model.TimeTo,
                Date = model.Date
            };
        }
    }
}
