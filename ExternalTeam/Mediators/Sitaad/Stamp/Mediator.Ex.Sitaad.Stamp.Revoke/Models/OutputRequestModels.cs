using Mediator.Ex.Sitaad.Stamp.Revoke.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.Revoke.Models
{
    public class OutputRequest
    {
        [JsonProperty("accessId")]
        public string AccessId { get; set; }

        [JsonProperty("requestNationalID")]
        public string RequestNationalId { get; set; }

        [JsonProperty("usedTrackingCode")]
        public string UsedTrackingCode { get; set; }

        [JsonProperty("usedInfo")]
        public List<OutputUsedInfo> UsedInfo { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string accessId)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                AccessId = accessId,
                UsedTrackingCode = inputRequest.UsedTrackingCode,
                RequestNationalId = inputRequest.RequestNationalId,
                UsedInfo = inputRequest.UsedInfo.AnyNotNull() ? inputRequest.UsedInfo.Select(OutputUsedInfo.Set).ToList() : null
            };
        }
    }
}
