using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models
{
    public class ResultDataTest
    {
        public List<ResultContentTest> Content { get; set; }

        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null) return null;

            return new ResultDataTest()
            {
                Content = response.Content?.Select(e=> ResultContentTest.Create(e)).ToList(),
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount
            };
        }
    }
}
