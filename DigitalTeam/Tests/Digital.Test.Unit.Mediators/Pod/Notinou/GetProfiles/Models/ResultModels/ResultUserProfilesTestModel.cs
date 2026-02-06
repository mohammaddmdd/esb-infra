using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResultModels
{
    public class ResultUserProfilesTest
    {
        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public long? SecondaryProfileCount { get; set; }

        public List<ResultSecondaryProfilesTest> SecondaryProfiles { get; set; }

        public string UpdateTime { get; set; }

        public static ResultUserProfilesTest Create(ResponseContentTest data)
        {
            return new ResultUserProfilesTest()
            {
                Id = data.Id,
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryProfileCount = data.SecondaryProfileCount,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                SecondaryProfiles = data.SecondaryProfiles?.Select(ResultSecondaryProfilesTest.Create).ToList()
            };
        }
    }
}