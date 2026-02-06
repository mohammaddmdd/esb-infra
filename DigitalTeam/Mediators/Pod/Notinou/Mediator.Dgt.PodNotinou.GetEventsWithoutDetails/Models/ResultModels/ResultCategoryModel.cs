using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResultModels
{
    internal class ResultCategory
    {
        public bool? Active { get; set; }

        public string DisplayName { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public long? OwnerId { get; set; }

        public string UpdateTime { get; set; }

        public bool? UserDefined { get; set; }

        public static ResultCategory Create(ResponseCategory data , ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCategory()
            {
                Active = data.Active,
                DisplayName = data.DisplayName,
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Name = data.Name,
                OwnerId = data.OwnerId,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UserDefined = data.UserDefined,
            };
        }
    }
}
