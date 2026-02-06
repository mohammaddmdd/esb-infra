using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Helpers;
using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResultModels
{
    internal class ResultAction
    {
        public string Name { get; set; }

        public long? Id { get; set; }

        public string Type { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public ResultTemplate Template { get; set; }

        public static ResultAction Create(ResponseAction data, ILogger logger)
        {
            if (data == null) return null;

            return new ResultAction()
            {
                Template = ResultTemplate.Create(data.Template,logger),
                Name = data.Name,
                Id = data.Id,
                Type = data.Type,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
            };
        }
    }
}
