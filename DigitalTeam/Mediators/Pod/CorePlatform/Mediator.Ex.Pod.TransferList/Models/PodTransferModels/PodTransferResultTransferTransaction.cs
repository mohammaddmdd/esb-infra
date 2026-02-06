using Mediator.Ex.Pod.TransferList.Helpers;
using Mediator.Ex.Pod.TransferList.Models.ResponseModels;
using Mediator.Ex.Pod.TransferList.ResultModels;

namespace Mediator.Ex.Pod.TransferList.Models.PodTransferModels
{
    public class PodTransferResultTransferTransaction
    {
        public long? Id { get; set; }

        public PodTransferResultCustomerProfile CustomerProfile { get; set; }

        public string RequestDate { get; set; }

        public string TransferDate { get; set; }

        public string CancelDate { get; set; }

        public decimal? Amount { get; set; }

        public string TransactionId { get; set; }

        public string Description { get; set; }

        public string ToolId { get; set; }

        public string ToolCode { get; set; }

        public string Type { get; set; }

        public string Status { get; set; }

        public PodTransferResultWallet Wallet { get; set; }

        public PodTransferResultCurrency Currency { get; set; }

        public PodTransferResultDestUser DestUser { get; set; }

        internal static PodTransferResultTransferTransaction Create(ResponseTransferTransaction data)
        {
            if (data == null) return null;

            var results = new PodTransferResultTransferTransaction
            {
                Id = data.Id,
                CustomerProfile = PodTransferResultCustomerProfile.Create(data.CustomerProfile),
                RequestDate = data.RequestDate.ToSafeStringDateTimeWithoutDefault(),
                TransferDate = data.TransferDate.ToSafeStringDateTimeWithoutDefault(),
                CancelDate = data.CancelDate.ToSafeStringDateTimeWithoutDefault(),
                Amount = data.Amount,
                TransactionId = data.UniqueId,
                Description = data.Description,
                ToolId = data.ToolId,
                ToolCode = data.ToolCode,
                Type = data.Type,
                Status = data.Status,
                Wallet = PodTransferResultWallet.Create(data.Wallet),
                Currency = PodTransferResultCurrency.Create(data.Currency),
                DestUser = PodTransferResultDestUser.Create(data.DestUser)
            };

            return results;
        }
    }
}
