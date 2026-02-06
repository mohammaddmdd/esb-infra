using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Helpers;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResultModels
{
    public class ResultSecondaryProfile
    {
        public string InsertTimestamp { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string UpdateTimestamp { get; set; }

        public string Email { get; set; }

        public List<string> Mobile { get; set; }

        public static List<ResultSecondaryProfile> Create(List<ResponseSecondaryProfile> data, ILogger logger)
        {
            if (data == null) return null;

            var results = data.Select(s => new ResultSecondaryProfile
            {
                InsertTimestamp = s.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(logger),
                SecondaryId = s.SecondaryId,
                SecondaryIdType = s.SecondaryIdType,
                UpdateTimestamp = s.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(logger),
                Email = s.Email,
                Mobile = s.Mobile
            }).ToList();

            return results;
        }
    }
}
