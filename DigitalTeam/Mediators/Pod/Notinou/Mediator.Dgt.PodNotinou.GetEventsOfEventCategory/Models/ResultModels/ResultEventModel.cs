using Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Models.ResultModels
{
    public class ResultEvent
    {
        public bool? BusinessActivation { get; set; }

        public long? Id { get; set; }

        public string EventName { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public string FinancialActivationState { get; set; }

        public static ResultEvent Create(ResponseEvent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultEvent()
            {
                Id = data.Id,
                BusinessActivation = data.BusinessActivation,
                EventName = data.EventName,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                FinancialActivationState = data.FinancialActivationState
            };
        }
    }
}
