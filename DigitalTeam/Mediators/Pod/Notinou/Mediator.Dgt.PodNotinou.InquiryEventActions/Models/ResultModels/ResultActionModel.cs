using Mediator.Dgt.PodNotinou.InquiryEventActions.Helpers;
using Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.InquiryEventActions.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResultModels
{
    public class ResultAction
    {
        public string ActionName { get; set; }

        public string ActionType { get; set; }

        public long? ActionId { get; set; }

        public string Template { get; set; }

        public long? TemplateId { get; set; }

        public bool? Customizable { get; set; }

        public string MaskPattern { get; set; }

        public decimal? Price { get; set; }

        public long? OwnerId { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public List<ResultConfigDetail> ConfigDetails { get; set; }

        public ResultPushMetadata PushMetadata { get; set; }

        public ResultSmsMetadata SmsMetadata { get; set; }

        public ResultEmailMetadata EmailMetadata { get; set; }

        public List<ResultExtraTemplate> ExtraTemplateInfo { get; set; }

        public static ResultAction Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultAction()
            {
                ActionName = data.ActionName,
                ActionType = data.ActionType,
                Customizable = data.Customizable,
                Template = data.Template,
                ActionId = data.Id,
                Price = data.Price,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                OwnerId = data.Owner,
                MaskPattern = data.MaskPattern,
                TemplateId = data.TemplateId,
                SmsMetadata = ResultSmsMetadata.Create(data.SmsMetadata),
                EmailMetadata = ResultEmailMetadata.Create(data.EmailMetadata),
                PushMetadata = ResultPushMetadata.Create(data.PushMetadata),
                ExtraTemplateInfo = data.ExtraTemplateInfo?.Select(x => ResultExtraTemplate.Create(x, logger)).ToList(),
                ConfigDetails = data.ConfigDetails?.Select(ResultConfigDetail.Create).ToList()
            };
        }
    }
}
