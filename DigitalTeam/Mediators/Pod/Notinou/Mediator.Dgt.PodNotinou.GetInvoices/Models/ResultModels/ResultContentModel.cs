using Mediator.Dgt.PodNotinou.GetInvoices.Helpers;
using Mediator.Dgt.PodNotinou.GetInvoices.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetInvoices.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetInvoices.Models.ResultModels
{
    internal class ResultContent
    {
        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public long? CoreId { get; set; }

        public string State { get; set; }

        public string PaymentType { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string TimeType { get; set; }

        public string IssueDate { get; set; }

        public string Deadline { get; set; }

        public string RequestId { get; set; }

        public long? InvoiceSettingId { get; set; }

        public static ResultContent Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultContent()
            {
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                CoreId = data.CoreId,
                State = data.State,
                PaymentType = data.PaymentType,
                FromDate = data.FromDate,
                ToDate = data.ToDate,
                TimeType = data.TimeType,
                IssueDate = data.IssueDateTimeStamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Deadline = data.DeadlineTimeStamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                RequestId = data.RequestId,
                InvoiceSettingId = data.InvoiceSettingId
            };
        }
    }
}
