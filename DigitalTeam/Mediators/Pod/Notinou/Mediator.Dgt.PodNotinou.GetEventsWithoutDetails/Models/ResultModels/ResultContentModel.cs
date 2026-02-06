using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResultModels
{
    internal class ResultContent
    {
        public bool? Active { get; set; }

        public List<ResultCategory> Categories { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public List<ResultProfile> Profiles { get; set; }

        public string UpdateTime { get; set; }

        public static ResultContent Create(ResponseContent data , ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultContent()
            {
                Active = data.Active,
                Categories = data.Categories?.Select(e=> ResultCategory.Create(e , logger)).ToList(),
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Name = data.Name,
                Profiles = data.Profiles?.Select(e => ResultProfile.Create(e, logger)).ToList(),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
            };
        }
    }
}
