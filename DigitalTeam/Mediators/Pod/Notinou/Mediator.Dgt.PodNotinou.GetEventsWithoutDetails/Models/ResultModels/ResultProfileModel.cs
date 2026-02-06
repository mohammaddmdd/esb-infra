using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResultModels
{
    internal class ResultProfile
    {
        public bool? BusinessActivation { get; set; }

        public List<ResultContactInfo> ContactInfo { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string UpdateTime { get; set; }

        public string FinancialActivationState { get; set; }

        public bool? WithPrimaryContactInfo { get; set; }

        public static ResultProfile Create(ResponseProfile data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultProfile()
            {
                BusinessActivation = data.BusinessActivation,
                ContactInfo = data.ContactInfo?.Select(e => ResultContactInfo.Create(e, logger)).ToList(),
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                FinancialActivationState = data.FinancialActivationState,
                WithPrimaryContactInfo = data.WithPrimaryContactInfo
            };
        }
    }
}
