using Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Helpers;
using Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Models.ResultModels
{
    public class ResultSettlement
    {
        public decimal? Amount { get; set; }

        public string Status { get; set; }

        public string ReferenceId { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string DestinationToolId { get; set; }

        public long? SettlementId { get; set; }

        public long? DocumentItemId { get; set; }

        public string ReturnDepositNumber { get; set; }

        public ResultDetailType DetailType { get; set; }

        public string SourceDescription { get; set; }

        public static ResultSettlement Create(ResponseSettlement data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultSettlement()
            {
                Amount = data.Amount,
                DestinationToolId = data.ToolId,
                SettlementId = data.Id,
                Description = data.Description,
                Status = data.Status,
                ReferenceId = null,
                RecieverName = data.FirstName,
                RecieverLastName = data.LastName,
                TransactionId = data.UniqueId,
                ReturnDepositNumber = null,
                DocumentItemId = data.DocumentItemId,
                TransactionDate = data.SettleDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                SourceDescription = data.SourceDescription,
                DetailType = ResultDetailType.Create(data.DetailType)
            };
        }
    }
}