using Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Helpers;
using Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.ResultModels
{
    public class ResultContent
    {
        public long? CoreId { get; set; }

        public string FromDate { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string IssueDate { get; set; }

        public string PaymentType { get; set; }

        public string State { get; set; }

        public string TimeType { get; set; }

        public string ToDate { get; set; }

        public string UpdateTime { get; set; }

        public string Deadline { get; set; }

        public string RequestId { get; set; }

        public long? InvoiceSettingId { get; set; }

        public static ResultContent Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultContent()
            {
                CoreId = data.CoreId,
                FromDate = data.FromDate,
                Id = data.Id,
                PaymentType = data.PaymentType,
                State = data.State,
                TimeType = data.TimeType,
                ToDate = data.ToDate,
                RequestId = data.RequestId,
                InvoiceSettingId = data.InvoiceSettingId,
                Deadline = data.DeadlineTimeStamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                IssueDate = data.IssueDateTimeStamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}