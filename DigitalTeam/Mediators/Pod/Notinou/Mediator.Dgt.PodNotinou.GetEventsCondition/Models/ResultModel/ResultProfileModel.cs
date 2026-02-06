using Mediator.Dgt.PodNotinou.GetEventsCondition.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResultModel
{
    public class ResultProfile
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public bool? BusinessActivation { get; set; }

        public List<ResultCondition> Conditions { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public long? Id { get; set; }

        public string FinancialActivationState { get; set; }

        public static ResultProfile Create(ResponseProfile data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultProfile()
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                BusinessActivation = data.BusinessActivation,
                Conditions = data.Conditions?.Select(e => ResultCondition.Create(e, logger)).ToList(),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                Id = data.Id,
                FinancialActivationState = data.FinancialActivationState
            };
        }
    }
}
