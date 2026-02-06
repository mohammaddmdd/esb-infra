using Mediator.Ex.Pod.TransferList.Helpers;
using Mediator.Ex.Pod.TransferList.Models.ResponseModels;
using Mediator.Ex.Pod.TransferList.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Pod.TransferList.Models.ResultModels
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

        internal static List<PodTransferResultTransferTransaction> Create(List<ResponseTransferTransaction> transferTransaction)
        {
            if (transferTransaction == null || transferTransaction.Count == 0) return null;


            var results = transferTransaction.Select(s => new PodTransferResultTransferTransaction
            {
                Id = s.Id,
                CustomerProfile = PodTransferResultCustomerProfile.Create(s.CustomerProfile),
                RequestDate = s.RequestDate.ToSafeStringDateTimeWithoutDefault(),
                TransferDate = s.TransferDate.ToSafeStringDateTimeWithoutDefault(),
                CancelDate = s.CancelDate.ToSafeStringDateTimeWithoutDefault(),
                Amount = s.Amount,
                TransactionId = s.UniqueId,
                Description = s.Description,
                ToolId = s.ToolId,
                ToolCode = s.ToolCode,
                Type = s.Type,
                Status = s.Status,
                Wallet = PodTransferResultWallet.Create(s.Wallet),
                Currency = PodTransferResultCurrency.Create(s.Currency),
                DestUser = PodTransferResultDestUser.Create(s.DestUser)

            }).ToList();

            return results;
        }
    }
}
