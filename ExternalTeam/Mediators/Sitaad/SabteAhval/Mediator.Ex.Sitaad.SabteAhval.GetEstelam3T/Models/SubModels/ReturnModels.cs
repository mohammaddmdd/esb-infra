using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class Return
    {
        [JsonProperty("estelam3TPersonInfoResult")]
        public EstelamPersonInfo EstelamPersonInfo { get; set; }

        [JsonProperty("trackingInfo")]
        public TrackingInfo TrackingInfo { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
