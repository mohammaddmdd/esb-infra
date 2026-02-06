using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Shared;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileEvents.Builders.ResultModelBuilder
{
    public class ResultProfileTest
    {
        public string InsertTime { get; set; }

        public List<ResultConditionTest> Conditions { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        internal static List<ResultProfileTest> Create(List<ResponseProfile> data)
        {
            return data.Select(e => new ResultProfileTest()
            {
                InsertTime = e.InsertTime.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat).ToSafeString(),
                Conditions = ResultConditionTest.Create(e.Conditions),
                PrimaryId = e.PrimaryId.ToSafeString(),
                PrimaryIdType = e.PrimaryIdType.ToSafeString(),
                SecondaryId = e.SecondaryId.ToSafeString(),
                SecondaryIdType = e.SecondaryIdType.ToSafeString()
            }).ToList();
        }
    }
}