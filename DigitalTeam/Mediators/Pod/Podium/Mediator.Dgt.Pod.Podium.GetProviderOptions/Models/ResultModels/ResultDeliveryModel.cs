using Mediator.Dgt.Pod.Podium.GetProviderOptions.Helpers;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResultModels
{
    public class ResultDelivery
    {
        public string Date { get; set; }

        public long? OptionId { get; set; }

        public string From { get; set; }

        public string To { get; set; }

        public static ResultDelivery Create(ResponseDelivery data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultDelivery()
            {
                OptionId = data.OptionId,
                From = data.From.ConvertSecondToDateTimeString(logger, ConstVariables.ResultDateTimeFormat),
                To = data.To.ConvertSecondToDateTimeString(logger, ConstVariables.ResultDateTimeFormat),
                Date = data.Date
            };
        }
    }
}
