using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models
{
    public class ResultDataTest
    {
        public List<ResultUserProfilesTest> UserProfiles { get; set; }

        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount,
                UserProfiles = response.Content?.Select(ResultUserProfilesTest.Create).ToList()
            };
        }
    }
}