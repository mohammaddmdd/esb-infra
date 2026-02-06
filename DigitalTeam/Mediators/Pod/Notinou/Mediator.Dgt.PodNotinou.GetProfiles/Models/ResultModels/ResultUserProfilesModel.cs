using Mediator.Dgt.PodNotinou.GetProfiles.Helpers;
using Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfiles.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResultModels
{
    internal class ResultUserProfiles
    {
        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public long? SecondaryProfileCount { get; set; }

        public List<ResultSecondaryProfiles> SecondaryProfiles { get; set; }

        public string UpdateTime { get; set; }

        public List<ResultContactInfo> ContactInfo { get; set; }

        public bool? WithPrimaryContactInfo { get; set; }

        public List<ResultRole> Roles { get; set; }

        public static ResultUserProfiles Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultUserProfiles()
            {
                Id = data.Id,
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryProfileCount = data.SecondaryProfileCount,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                WithPrimaryContactInfo = data.WithPrimaryContactInfo,
                Roles = data.Roles?.Select(x => ResultRole.Create(x, logger)).ToList(),
                SecondaryProfiles = data.SecondaryProfiles?.Select(x => ResultSecondaryProfiles.Create(x, logger)).ToList(),
                ContactInfo = data.ContactInfo?.Select(x => ResultContactInfo.Create(x, logger)).ToList()
            };
        }
    }
}