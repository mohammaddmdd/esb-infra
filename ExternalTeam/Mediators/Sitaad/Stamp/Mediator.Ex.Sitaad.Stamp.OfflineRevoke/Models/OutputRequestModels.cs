using Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models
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
        public List<UsedInfoOutputRequest> UsedInfo { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string accessId)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                AccessId = accessId,
                UsedTrackingCode = inputRequest.UsedTrackingCode,
                RequestNationalId = inputRequest.RequestNationalId,
                UsedInfo = inputRequest.UsedInfo.AnyNotNull() ? inputRequest.UsedInfo.Select(UsedInfoOutputRequest.Set).ToList() : null
            };
        }
    }
}
