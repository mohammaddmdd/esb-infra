using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResultModels
{
    public class ResultContentTest
    {
        public bool? Active { get; set; }

        public List<ResultCategoryTest> Categories { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public List<ResultProfileTest> Profiles { get; set; }

        public string UpdateTime { get; set; }

        public static ResultContentTest Create(ResponseContentTest data)
        {
            if (data == null)
                return null;

            return new ResultContentTest()
            {
                Active = data.Active,
                Categories = data.Categories?.Select(ResultCategoryTest.Create).ToList(),
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Name = data.Name,
                Profiles = data.Profiles?.Select(ResultProfileTest.Create).ToList(),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
            };
        }
    }
}
