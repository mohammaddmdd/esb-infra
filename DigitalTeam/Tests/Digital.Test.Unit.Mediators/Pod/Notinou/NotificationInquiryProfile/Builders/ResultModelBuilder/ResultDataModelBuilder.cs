using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResultModels;
using System.Linq;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                TotalCount = response.TotalCount,
                Profiles = response.Content.Select(e => CreateResultProfile(e)).ToList()
            };
        }

        public ResultProfile CreateResultProfile(ResponseUserProfileWithSecondaryList data)
        {
            if (data == null) return null;

            var results = new ResultProfile
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryProfileCount = data.SecondaryProfileCount,
                Email = data.Email,
                Mobile = data.Mobile,
                InsertTimestamp = data.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeFormat),
                UpdateTimestamp = data.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeFormat),
                SecondaryProfiles = data.SecondaryProfiles.Select(e => CreateResultSecondaryProfile(e)).ToList()
            };

            return results;
        }

        public ResultSecondaryProfile CreateResultSecondaryProfile(ResponseSecondaryProfile data)
        {
            if (data == null) return null;

            var results = new ResultSecondaryProfile
            {
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                Email = data.Email,
                Mobile = data.Mobile,
                UpdateTimestamp = data.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeFormat),
                InsertTimestamp = data.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeFormat)
            };

            return results;
        }
    }
}
