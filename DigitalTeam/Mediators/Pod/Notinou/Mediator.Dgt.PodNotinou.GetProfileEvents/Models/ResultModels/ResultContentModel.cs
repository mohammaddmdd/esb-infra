using Mediator.Dgt.PodNotinou.GetProfileEvents.Helpers;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels
{
    public class ResultContent
    {
        public string Description { get; set; }

        public string InsertTimestamp { get; set; }

        public string UpdateTimestamp { get; set; }

        public string EventName { get; set; }

        public string EventId { get; set; }

        public List<ResultProfile> Profiles { get; set; }

        public string ProfileCount { get; set; }

        public static List<ResultContent> Create(List<ResponseContent> data, ILogger logger)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultContent()
            {
                Description = e.Description.ToSafeString(),
                InsertTimestamp = e.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat).ToSafeString(),
                UpdateTimestamp = e.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat).ToSafeString(),
                EventName = e.EventName.ToSafeString(),
                EventId = e.EventId.ToSafeString(),
                Profiles = ResultProfile.Create(e.Profiles, logger),
                ProfileCount = e.ProfileCount.ToSafeString(),
            }).ToList();
        }
    }
}
