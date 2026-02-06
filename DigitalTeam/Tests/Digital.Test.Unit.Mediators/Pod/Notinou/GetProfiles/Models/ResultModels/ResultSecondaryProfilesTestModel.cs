using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResultModels
{
    public class ResultSecondaryProfilesTest
    {
        public string InsertTime { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string UpdateTime { get; set; }

        public static ResultSecondaryProfilesTest Create(ResponseSecondaryProfilesTest data)
        {
            return new ResultSecondaryProfilesTest()
            {
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat)
            };
        }
    }
}