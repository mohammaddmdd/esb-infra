using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Helpers;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultIssueAutomatic
    {
        public string CurrentJobFromDate { get; set; }

        public string CurrentJobToDate { get; set; }

        public string CycleNumber { get; set; }

        public bool? FromBeginningYear { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string NextIssueDateTime { get; set; }

        public string UpdateTime { get; set; }

        public ResultVariable Variables { get; set; }

        public static ResultIssueAutomatic Create(ResponseIssueAutomatic data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultIssueAutomatic()
            {
                CurrentJobFromDate = data.CurrentJobFromDate,
                CurrentJobToDate = data.CurrentJobToDate,
                CycleNumber = data.CycleNumber,
                FromBeginningYear = data.FromBeginningYear,
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                NextIssueDateTime = data.NextIssueDateTimeStamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Variables = ResultVariable.Create(data.Variables, logger)
            };
        }
    }
}
