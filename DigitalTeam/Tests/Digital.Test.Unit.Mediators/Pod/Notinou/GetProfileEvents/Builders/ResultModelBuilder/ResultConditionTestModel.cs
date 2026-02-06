using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Helpers;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileEvents.Builders.ResultModelBuilder
{
    public class ResultConditionTest
    {
        public string ConditionId { get; set; }

        public string OriginId { get; set; }

        public string Active { get; set; }

        public string Priority { get; set; }

        public string Customized { get; set; }

        public string Original { get; set; }

        public List<object> ConditionStatement { get; set; }

        public List<object> ActionStatement { get; set; }

        public ResultTimeRestrictionTest TimeRestriction { get; set; }

        internal static List<ResultConditionTest> Create(List<ResponseCondition> data)
        {
            return data.Select(e => new ResultConditionTest()
            {
                ConditionId = e.ConditionId.ToSafeString(),
                OriginId = e.OriginId.ToSafeString(),
                Original = e.Original.ToSafeString(),
                Priority = e.Priority.ToSafeString(),
                Active = e.Active.ToSafeString(),
                Customized = e.Customized.ToSafeString(),
                ConditionStatement = CommonHelper.ConvertCamelConditionStatementToPascal(e.ConditionStatement),
                ActionStatement = CommonHelper.ConvertCamelActionStatementToPascal(e.ActionStatement),
                TimeRestriction = ResultTimeRestrictionTest.Create(e.TimeRestriction)
            }).ToList();
        }
    }
}