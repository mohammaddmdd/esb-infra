using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models
{
    public class ResultDataTest
    {
        public List<ResultProfileActionTest> ProfileActions { get; set; }

        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null) return null;

            return new ResultDataTest()
            {
                ProfileActions = response.Content?.Select(ResultProfileActionTest.Create).ToList(),
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount
            };
        }
    }
}