using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResultModels
{
    public class ResultProfileEventTest
    {
        public bool? Active { get; set; }

        public List<ResultCategoryTest> Categories { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public List<ResultProfileTest> Profiles { get; set; }

        public string UpdateTime { get; set; }

        public static ResultProfileEventTest Create(ResponseContentTest data)
        {
            if (data == null)
                return null;

            return new ResultProfileEventTest()
            {
                Active = data.Active,
                Categories = data.Categories?.Select(ResultCategoryTest.Create).ToList(),
                Id = data.Id,
                Name = data.Name,
                Profiles = data.Profiles?.Select(ResultProfileTest.Create).ToList(),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat)
            };
        }
    }
}