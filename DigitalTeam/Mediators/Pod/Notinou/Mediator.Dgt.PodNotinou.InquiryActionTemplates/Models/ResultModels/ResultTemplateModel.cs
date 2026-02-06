using Mediator.Dgt.PodNotinou.InquiryActionTemplates.Helpers;
using Mediator.Dgt.PodNotinou.InquiryActionTemplates.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.InquiryActionTemplates.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.InquiryActionTemplates.Models.ResultModels
{
    public class ResultTemplate
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string Template { get; set; }

        public decimal? Price { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public static ResultTemplate Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultTemplate()
            {
                Title = data.Title,
                Template = data.Template,
                Id = data.Id,
                Price = data.Price,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}
