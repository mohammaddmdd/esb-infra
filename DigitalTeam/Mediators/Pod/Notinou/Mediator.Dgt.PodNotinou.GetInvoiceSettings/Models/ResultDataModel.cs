using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models
{
    internal class ResultData
    {
        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public List<ResultInvoiceSetting> InvoiceSettings { get; set; }

        public static ResultData Create(Response response, ILogger logger)
        {
            if (response == null)
                return null;
            return new ResultData()
            {
                TotalCount = response.TotalCount,
                ReferenceNumber = response.ReferenceId,
                InvoiceSettings = response.Content?.Select(e => ResultInvoiceSetting.Create(e, logger)).ToList()
            };
        }
    }
}
