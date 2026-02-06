using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResultModels
{
    internal class ResultProfileEvent
    {
        public bool? Active { get; set; }

        public List<ResultCategory> Categories { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public List<ResultProfile> Profiles { get; set; }

        public string UpdateTime { get; set; }

        public static ResultProfileEvent Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultProfileEvent()
            {
                Active = data.Active,
                Categories = data.Categories?.Select(e => ResultCategory.Create(e, logger)).ToList(),
                Id = data.Id,
                Name = data.Name,
                Profiles = data.Profiles?.Select(e => ResultProfile.Create(e, logger)).ToList(),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}