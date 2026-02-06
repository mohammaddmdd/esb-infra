using Mediator.Dgt.PodNotinou.GetProfiles.Helpers;
using Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfiles.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResultModels
{
    internal class ResultSecondaryProfilesContactInfo
    {
        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public string Mobile { get; set; }

        public long? SsoId { get; set; }

        public bool? Inherited { get; set; }

        public string OriginLevel { get; set; }

        public string Email { get; set; }

        public static ResultSecondaryProfilesContactInfo Create(ResponseSecondaryProfilesContactInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultSecondaryProfilesContactInfo()
            {
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Mobile = data.Mobile,
                SsoId = data.SsoId,
                Inherited = data.Inherited,
                OriginLevel = data.OriginLevel,
                Email = data.Email
            };
        }
    }
}
