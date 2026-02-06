using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResultModels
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
                Id = data.Id,
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ContactInfo = data.ContactInfo?.Select(ResultContactInfoTest.Create).ToList(),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat)
            };
        }
    }
}