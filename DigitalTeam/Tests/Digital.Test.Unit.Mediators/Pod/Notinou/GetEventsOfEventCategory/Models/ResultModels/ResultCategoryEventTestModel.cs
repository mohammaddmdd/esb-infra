using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models.ResultModels
{
    internal class ResultCategoryEventTest
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public long? Id { get; set; }

        public List<ResultEventTest> Events { get; set; }

        public long? TotalEvent { get; set; }

        public static ResultCategoryEventTest Create(ResponseContentTest data)
        {
            if (data == null)
                return null;

            return new ResultCategoryEventTest()
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Events = data.Events?.Select(ResultEventTest.Create).ToList(),
                TotalEvent = data.TotalEvent
            };
        }
    }
}
