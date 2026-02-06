using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResultModels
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

        public static ResultProfile Create(ResponseProfile data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultProfile()
            {
                BusinessActivation = data.BusinessActivation,
                Id = data.Id,
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ContactInfo = data.ContactInfo?.Select(e => ResultContactInfo.Create(e, logger)).ToList(),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}