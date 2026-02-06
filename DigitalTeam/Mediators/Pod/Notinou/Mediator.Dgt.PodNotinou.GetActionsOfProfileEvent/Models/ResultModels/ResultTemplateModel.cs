using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Helpers;
using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResultModels
{
    internal class ResultTemplate
    {
        public string Content { get; set; }

        public long? Id { get; set; }

        public string Title { get; set; }

        public bool? Customizable { get; set; }

        public bool? Customized { get; set; }

        public bool? Inherited { get; set; }

        public string TemplateLevel { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public decimal? Price { get; set; }

        public static ResultTemplate Create(ResponseTemplate data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultTemplate()
            {
                TemplateLevel = data.TemplateLevel,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Customizable = data.Customizable,
                Customized = data.Customized,
                Inherited = data.Inherited,
                Content = data.Content,
                Id = data.Id,
                Price = data.Price,
                Title = data.Title
            };
        }
    }
}
