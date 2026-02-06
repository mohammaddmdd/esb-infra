using Mediator.Ex.Pod.PodTransfer.Helper;
using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultTransferTransaction
    {
        public long? Id { get; set; }

        public decimal? Amount { get; set; }

        public string RequestDate { get; set; }

        public ResultCustomerProfile CustomerProfile { get; set; }

        public string TransferDate { get; set; }

        public string Status { get; set; }

        public ResultCurrency Currency { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public ResultDestUser DestUser { get; set; }

        public ResultWallet Wallet { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public string Type { get; set; }

        public string CancelDate { get; set; }

        public ResultDetailType DetailType { get; set; }

        public ResultIssuer Issuer { get; set; }

        public ResultCustomerAccount CustomerAccount { get; set; }

        public ResultPolTransfer PolTransfer { get; set; }

        public string SrcToolId { get; set; }

        public string SrcToolCode { get; set; }

        public string PaymentId { get; set; }

        internal static ResultTransferTransaction Create(ResponseResultData data)
        {
            if (data == null) return null;

            return new ResultTransferTransaction()
            {
                Id = data.Id,
                Amount = data.Amount,
                CancelDate = data.CancelDate.ToSafeStringDateTimeWithoutDefault(),
                Currency = ResultCurrency.Create(data.Currency),
                CustomerProfile = ResultCustomerProfile.Create(data.CustomerProfileSrv),
                Description = data.Description,
                DestUser = ResultDestUser.Create(data.DestUserSrv),
                RequestDate = data.RequestDate.ToSafeStringDateTimeWithoutDefault(),
                Status = data.Status,
                ToolCode = data.ToolCode,
                ToolId = data.ToolId,
                TransferDate = data.TransferDate.ToSafeStringDateTimeWithoutDefault(),
                Type = data.Type,
                TransactionId = data.UniqueId,
                Wallet = ResultWallet.Create(data.WalletSrv),
                DetailType = ResultDetailType.Create(data.DetailType),
                Issuer = ResultIssuer.Create(data.Issuer),
                CustomerAccount = ResultCustomerAccount.Create(data.CustomerAccount),
                PolTransfer = ResultPolTransfer.Create(data.PolTransfer),
                SrcToolId = data.SrcToolId,
                SrcToolCode = data.SrcToolCode,
                PaymentId = data.PaymentId
            };
        }
    }
}
