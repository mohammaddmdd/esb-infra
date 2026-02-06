using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels
{
    public class ResultConditionStatement
    {
        public string Field { get; set; }

        public string Opp { get; set; }

        public string Val { get; set; }

        public string Popp { get; set; }

        public string Pfield { get; set; }

        internal static List<ResultConditionStatement> Create(List<ResponseConditionStatement> data)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultConditionStatement()
            {
                Field = e.Field.ToSafeString(),
                Opp = e.Opp.ToSafeString(),
                Val = e.Val.ToSafeString(),
                Popp = e.Popp.ToSafeString(),
                Pfield = e.Pfield.ToSafeString(),
            }).ToList();
        }
    }
}
