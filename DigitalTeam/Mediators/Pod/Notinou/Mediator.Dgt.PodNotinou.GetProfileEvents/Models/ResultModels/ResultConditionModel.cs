using Mediator.Dgt.PodNotinou.GetProfileEvents.Helpers;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels
{
    public class ResultCondition
    {
        public string ConditionId { get; set; }

        public string OriginId { get; set; }

        public string Active { get; set; }

        public string Priority { get; set; }

        public string Customized { get; set; }

        public string Original { get; set; }

        public List<object> ConditionStatement { get; set; }

        public List<object> ActionStatement { get; set; }

        public ResultTimeRestriction TimeRestriction { get; set; }

        internal static List<ResultCondition> Create(List<ResponseCondition> data, ILogger logger)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultCondition()
            {
                ConditionId = e.ConditionId.ToSafeString(),
                OriginId = e.OriginId.ToSafeString(),
                Original = e.Original.ToSafeString(),
                Priority = e.Priority.ToSafeString(),
                Active = e.Active.ToSafeString(),
                Customized = e.Customized.ToSafeString(),
                ConditionStatement = CommonHelper.ConvertCamelConditionStatementToPascal(e.ConditionStatement, logger),
                ActionStatement = CommonHelper.ConvertCamelActionStatementToPascal(e.ActionStatement , logger),
                TimeRestriction = ResultTimeRestriction.Create(e.TimeRestriction),
            }).ToList();
        }
    }
}
