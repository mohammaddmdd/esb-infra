using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Switch.GetTrxMonitoringInformation.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public DateTime FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime UntilDate { get; set; }

        internal string SetSwitchRequest()
        {
            return new
            {
                fromDate = FromDate.ToString("yyyyMMddHHmmss"),
                untilDate = UntilDate.ToString("yyyyMMddHHmmss")
            }.ToJson();
        }
    }
}
