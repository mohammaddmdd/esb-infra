using Mediator.Dgt.PodNotinou.GetProfileEvents.Helpers;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels
{
    public class ResultProfile
    {
        public string InsertTime { get; set; }

        public List<ResultCondition> Conditions { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        internal static List<ResultProfile> Create(List<ResponseProfile> data, ILogger logger)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultProfile()
            {
                InsertTime = e.InsertTime.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat).ToSafeString(),
                Conditions = ResultCondition.Create(e.Conditions, logger),
                PrimaryId = e.PrimaryId.ToSafeString(),
                PrimaryIdType = e.PrimaryIdType.ToSafeString(),
                SecondaryId = e.SecondaryId.ToSafeString(),
                SecondaryIdType = e.SecondaryIdType.ToSafeString()
            }).ToList();
        }
    }
}
