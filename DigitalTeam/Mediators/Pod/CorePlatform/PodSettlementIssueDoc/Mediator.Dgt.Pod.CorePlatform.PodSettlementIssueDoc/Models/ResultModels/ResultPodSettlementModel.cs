using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Helpers;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultPodSettlement
    {
        public long? SettlementId { get; set; }

        public decimal? Amount { get; set; }

        public string Status { get; set; }

        public string DestinationToolId { get; set; }

        public string Description { get; set; }

        public string TransactionDate { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string ReferenceId { get; set; }

        public ResultDetailType DetailType { get; set; }

        public string SourceDescription { get; set; }

        public string TransactionId { get; set; }

        public string ReturnDepositNumber { get; set; }

        public long? DocumentItemId { get; set; }

        public static ResultPodSettlement Create(ResponsePodSettlement response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultPodSettlement()
            {
                Amount = response.Amount,
                Description = response.Description,
                SettlementId = response.Id,
                Status = response.Status,
                DestinationToolId = response.ToolId,
                DetailType = ResultDetailType.Create(response.DetailType),
                DocumentItemId = response.DocumentItemId,
                RecieverName = response.FirstName,
                RecieverLastName = response.LastName,
                ReferenceId = response.ReferenceId,
                ReturnDepositNumber = response.ReturnDepositNumber,
                TransactionDate = response.SettleDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateFormat, logger),
                SourceDescription = response.SourceDescription,
                TransactionId = response.UniqueId,
            };
        }

    }
}
