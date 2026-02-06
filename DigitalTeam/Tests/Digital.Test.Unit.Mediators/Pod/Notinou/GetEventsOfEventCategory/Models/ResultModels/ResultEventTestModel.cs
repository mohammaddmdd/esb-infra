using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models.ResultModels
{
    internal class ResultEventTest
    {
        public bool? BusinessActivation { get; set; }

        public long? Id { get; set; }

        public string EventName { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public static ResultEventTest Create(ResponseEventTest data)
        {
            if (data == null)
                return null;

            return new ResultEventTest()
            {
                Id = data.Id,
                BusinessActivation = data.BusinessActivation,
                EventName = data.EventName,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
            };
        }
    }
}
