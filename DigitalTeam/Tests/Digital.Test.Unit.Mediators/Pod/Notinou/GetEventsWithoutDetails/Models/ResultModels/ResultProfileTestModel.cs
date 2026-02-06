using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResultModels
{
    public class ResultProfileTest
    {
        public bool? BusinessActivation { get; set; }

        public List<ResultContactInfoTest> ContactInfo { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string UpdateTime { get; set; }

        public static ResultProfileTest Create(ResponseProfileTest data)
        {
            if (data == null)
                return null;

            return new ResultProfileTest()
            {
                BusinessActivation = data.BusinessActivation,
                ContactInfo = data.ContactInfo?.Select(ResultContactInfoTest.Create).ToList(),
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
            };
        }
    }
}
