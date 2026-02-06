using Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.OutputRequestModels
{
    public class OutputRequest
    {
        /// <summary>کد شهر مبدا سفارش</summary>
        [JsonProperty("source_city")]
        public string SourceCity { get; set; }

        /// <summary>کد شهر مقصد سفارش</summary>
        [JsonProperty("destination_city")]
        public string DestinationCity { get; set; }

        /// <summary>بسته های سفارش</summary>
        [JsonProperty("parcels")]
        public List<OutputRequestParcel> Parcels { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                DestinationCity = inputRequest.DestinationCity,
                SourceCity = inputRequest.SourceCity,
                Parcels = inputRequest?.Parcels?.Select(OutputRequestParcel.Create).ToList()
            };
        }
    }
}
