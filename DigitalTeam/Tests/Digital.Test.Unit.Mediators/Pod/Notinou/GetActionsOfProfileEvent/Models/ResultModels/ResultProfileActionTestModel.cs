using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResultModels
{
    public class ResultProfileActionTest
    {
        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public long? ActionCount { get; set; }

        public List<ResultActionTest> Actions { get; set; }

        public static ResultProfileActionTest Create(ResponseContentTest data)
        {
            if (data == null) return null;

            return new ResultProfileActionTest()
            {
                Actions = data.Actions?.Select(ResultActionTest.Create).ToList(),
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ActionCount = data.ActionCount
            };
        }
    }
}
