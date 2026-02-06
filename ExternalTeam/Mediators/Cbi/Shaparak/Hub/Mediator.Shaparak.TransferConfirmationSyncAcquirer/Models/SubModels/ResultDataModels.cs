using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.TransferConfirmationSyncAcquirer.Models.SubModels
{
    public class ResultData
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public long Amount { get; set; }
        public string SecurityFactor { get; set; }

        public static ResultData Set(Response  response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                TransactionId = response.TrackingNumber,
                ShaparakTID = response.TransactionId,
                Amount = response.Amount.ToSafeLong(),
                SecurityFactor = response.SecurityFactor
            };
        }
    }
}
