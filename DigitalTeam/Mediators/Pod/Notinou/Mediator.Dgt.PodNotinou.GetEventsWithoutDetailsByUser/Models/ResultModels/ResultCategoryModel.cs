using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Helpers;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResultModels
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

        public static ResultCategory Create(ResponseCategory data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCategory()
            {
                Active = data.Active,
                DisplayName = data.DisplayName,
                Id = data.Id,
                Name = data.Name,
                OwnerId = data.OwnerId,
                UserDefined = data.UserDefined,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}