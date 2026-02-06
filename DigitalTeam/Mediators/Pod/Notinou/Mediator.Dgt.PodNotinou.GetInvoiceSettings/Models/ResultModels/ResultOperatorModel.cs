using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Helpers;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Shared;
using Microsoft.Extensions.Logging;


namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultOperator
    {
        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public string PersianName { get; set; }

        public string UpdateTime { get; set; }

        public static ResultOperator Create(ResponseOperator data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultOperator()
            {
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Name = data.Name,
                PersianName = data.PersianName,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
            };
        }
    }
}
