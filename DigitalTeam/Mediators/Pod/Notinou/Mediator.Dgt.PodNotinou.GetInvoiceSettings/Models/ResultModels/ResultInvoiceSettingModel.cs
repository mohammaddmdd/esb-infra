using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Helpers;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultInvoiceSetting
    {
        public string DepositCode { get; set; }

        public string DepositName { get; set; }

        public long? DueDate { get; set; }

        public long? EventId { get; set; }

        public string EventName { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        //public List<ResultProduct> Products { get; set; }

        public bool? HasProduct { get; set; }

        public bool? Announcement { get; set; }

        public ResultAutomaticIssueVariableState AutomaticIssueVariableState { get; set; }

        public ResultIssueAutomatic IssueAutomatic { get; set; }

        public string Name { get; set; }

        public string OtherEventsDescription { get; set; }

        public string OtherEventsName { get; set; }

        public decimal? Price { get; set; }

        public ResultRedirectUri RedirectUri { get; set; }

        public string UpdateTime { get; set; }

        public static ResultInvoiceSetting Create(ResponseContent data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultInvoiceSetting()
            {
                DepositCode = data.DepositCode,
                DepositName = data.DepositName,
                DueDate = data.DueDate,
                EventId = data.EventId,
                EventName = data.EventName,
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                //Products = data.Products?.Select(e => ResultProduct.Create(e, logger)).ToList(),
                HasProduct = data.HasProduct,
                Announcement = data.Announcement,
                AutomaticIssueVariableState = ResultAutomaticIssueVariableState.Create(data.AutomaticIssueVariableStateSrv, logger),
                IssueAutomatic = ResultIssueAutomatic.Create(data.IssueAutomatic, logger),
                Name = data.Name,
                OtherEventsDescription = data.OtherEventsDescription,
                OtherEventsName = data.OtherEventsName,
                Price = data.Price,
                RedirectUri = ResultRedirectUri.Create(data.RedirectUri)
            };
        }
    }
}
