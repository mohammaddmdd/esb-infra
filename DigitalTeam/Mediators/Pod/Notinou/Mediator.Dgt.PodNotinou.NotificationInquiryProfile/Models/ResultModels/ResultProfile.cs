using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Helpers;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResultModels
{
    public class ResultProfile
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public long? SecondaryProfileCount { get; set; }

        public List<ResultSecondaryProfile> SecondaryProfiles { get; set; }

        public string InsertTimestamp { get; set; }

        public string UpdateTimestamp { get; set; }

        public string Email { get; set; }

        public List<string> Mobile { get; set; }

        public static List<ResultProfile> Create(List<ResponseUserProfileWithSecondaryList> data, ILogger logger)
        {
            if (data == null) return null;

            var results = data.Select(s => new ResultProfile
            {
                PrimaryId = s.PrimaryId,
                PrimaryIdType = s.PrimaryIdType,
                SecondaryProfileCount = s.SecondaryProfileCount,
                Email = s.Email,
                Mobile = s.Mobile,
                SecondaryProfiles = ResultSecondaryProfile.Create(s.SecondaryProfiles, logger),
                InsertTimestamp = s.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(logger),
                UpdateTimestamp = s.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(logger)
            }).ToList();

            return results;
        }
    }
}
