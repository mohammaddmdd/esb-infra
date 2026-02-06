using Mediator.Dgt.PodNotinou.ReissueInvoice.Helpers;
using Mediator.Dgt.PodNotinou.ReissueInvoice.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.ReissueInvoice.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.ReissueInvoice.Models.ResultModels
{
    public class ResultContent
    {
        public string FromDate { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string IssueDate { get; set; }

        public string PaymentType { get; set; }

        public string TimeType { get; set; }

        public string ToDate { get; set; }

        public string UpdateTime { get; set; }

        public string State { get; set; }

        public long? CoreId { get; set; }

        public string Deadline { get; set; }

        public long? InvoiceSettingId { get; set; }

        public string RequestId { get; set; }

        public static ResultContent Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultContent()
            {
                FromDate = data.FromDate,
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                IssueDate = data.IssueDateTimeStamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                PaymentType = data.PaymentType,
                TimeType = data.TimeType,
                ToDate = data.ToDate,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                State = data.State,
                CoreId = data.CoreId,
                Deadline = data.DeadlineTimeStamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                InvoiceSettingId = data.InvoiceSettingId,
                RequestId = data.RequestId
            };
        }
    }
}
