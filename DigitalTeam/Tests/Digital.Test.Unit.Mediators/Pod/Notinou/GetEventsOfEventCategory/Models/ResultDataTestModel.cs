using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models
{
    internal class ResultDataTest
    {
        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public List<ResultCategoryEventTest> CategoryEvents { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                TotalCount = response.TotalCount,
                ReferenceNumber = response.ReferenceId.ToSafeString(),
                CategoryEvents = response.Content?.Select(ResultCategoryEventTest.Create).ToList(),
            };
        }
    }
}
