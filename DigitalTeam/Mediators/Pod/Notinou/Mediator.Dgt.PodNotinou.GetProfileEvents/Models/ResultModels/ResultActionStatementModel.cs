using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels
{
    public class ResultActionStatement
    {
        public string Action { get; set; }

        public string Type { get; set; }

        public string Name { get; set; }

        public string PType { get; set; }

        internal static List<ResultActionStatement> Create(List<ResponseActionStatement> data)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultActionStatement()
            {
                Action = e.Action.ToSafeString(),
                Type = e.Type.ToSafeString(),
                Name = e.Name.ToSafeString(),
                PType = e.PType.ToSafeString()
            }).ToList();
        }
    }
}
