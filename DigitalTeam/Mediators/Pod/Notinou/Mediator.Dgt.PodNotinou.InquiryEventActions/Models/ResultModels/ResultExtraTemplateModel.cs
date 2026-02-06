using Mediator.Dgt.PodNotinou.InquiryEventActions.Helpers;
using Mediator.Dgt.PodNotinou.InquiryEventActions.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResultExtraTemplate
    {
        public decimal? Price { get; set; }

        public string Title { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public string Template { get; set; }

        public static ResultExtraTemplate Create(ResponseExtraTemplate data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultExtraTemplate()
            {
                Price = data.Price,
                Title = data.Title,
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Template = data.Template
            };
        }
    }
}
