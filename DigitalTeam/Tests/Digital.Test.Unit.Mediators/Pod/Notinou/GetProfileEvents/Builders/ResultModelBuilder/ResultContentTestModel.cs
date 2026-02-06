using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Shared;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileEvents.Builders.ResultModelBuilder
{
    public class ResultContentTest
    {
        public string Description { get; set; }

        public string InsertTimestamp { get; set; }

        public string UpdateTimestamp { get; set; }

        public string EventName { get; set; }

        public string EventId { get; set; }

        public List<ResultProfileTest> Profiles { get; set; }

        public string ProfileCount { get; set; }

        public static List<ResultContentTest> Create(List<ResponseContent> data)
        {
            return data.Select(e => new ResultContentTest()
            {
                Description = e.Description.ToSafeString(),
                InsertTimestamp = e.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat).ToSafeString(),
                UpdateTimestamp = e.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat).ToSafeString(),
                EventName = e.EventName.ToSafeString(),
                EventId = e.EventId.ToSafeString(),
                Profiles = ResultProfileTest.Create(e.Profiles),
                ProfileCount = e.ProfileCount.ToSafeString()
            }).ToList();
        }
    }
}