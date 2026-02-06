using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResultModels
{
    public class ResultAvailableOption
    {
        public string Date { get; set; }

        public List<long?> OptionIds { get; set; }

        public List<ResultDelivery> Deliveries { get; set; }

        public static ResultAvailableOption Create(ResponseAvailableOption data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultAvailableOption()
            {
                Date = data.Date,
                OptionIds = data.OptionIds,
                Deliveries = data.Deliveries?.Select(e => ResultDelivery.Create(e, logger)).ToList()
            };
        }
    }
}
