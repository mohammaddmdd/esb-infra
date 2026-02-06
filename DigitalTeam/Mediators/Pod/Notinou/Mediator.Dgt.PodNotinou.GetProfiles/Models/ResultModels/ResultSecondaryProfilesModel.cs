using Mediator.Dgt.PodNotinou.GetProfiles.Helpers;
using Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfiles.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResultModels
{
    internal class ResultSecondaryProfiles
    {
        public string InsertTime { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string UpdateTime { get; set; }

        public bool? WithPrimaryContactInfo { get; set; }

        public List<ResultRole> Roles { get; set; }

        public List<ResultSecondaryProfilesContactInfo> ContactInfo { get; set; }

        public static ResultSecondaryProfiles Create(ResponseSecondaryProfiles data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultSecondaryProfiles()
            {
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                WithPrimaryContactInfo = data.WithPrimaryContactInfo,
                Roles = data.Roles?.Select(x => ResultRole.Create(x, logger)).ToList(),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                ContactInfo = data.ContactInfo?.Select(x => ResultSecondaryProfilesContactInfo.Create(x, logger)).ToList(),
            };
        }
    }
}