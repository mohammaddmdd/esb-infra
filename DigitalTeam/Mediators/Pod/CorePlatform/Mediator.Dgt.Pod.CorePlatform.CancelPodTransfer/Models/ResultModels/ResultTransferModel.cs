using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultTransfer
    {
        public long? Id { get; set; }

        public ResultCustomerProfile CustomerProfile { get; set; }

        public ResultTransferToFollower TransferToFollower { get; set; }

        public long? RequestDate { get; set; }

        public long? TransferDate { get; set; }

        public long? CancelDate { get; set; }

        public long? Amount { get; set; }

        public string Description { get; set; }

        public string SrcToolId { get; set; }

        public string SrcToolCode { get; set; }

        public string ToolId { get; set; }

        public string ToolCode { get; set; }

        public string Type { get; set; }

        public string Status { get; set; }

        public ResultDetailType DetailType { get; set; }

        public ResultWallet Wallet { get; set; }

        public ResultCurrency Currency { get; set; }

        public ResultIssuer Issuer { get; set; }

        public static ResultTransfer Create(ResponseResultData data)
        {
            if (data == null)
                return null;

            return new ResultTransfer()
            {
                Id = data.Id,
                CustomerProfile = ResultCustomerProfile.Create(data.CustomerProfile),
                TransferToFollower = ResultTransferToFollower.Create(data.TransferToFollower),
                RequestDate = data.RequestDate,
                TransferDate = data.TransferDate,
                CancelDate = data.CancelDate,
                Amount = data.Amount,
                Description = data.Description,
                SrcToolId = data.SrcToolId,
                SrcToolCode = data.SrcToolCode,
                ToolId = data.ToolId,
                ToolCode = data.ToolCode,
                Type = data.Type,
                Status = data.Status,
                DetailType = ResultDetailType.Create(data.DetailType),
                Wallet = ResultWallet.Create(data.Wallet),
                Currency = ResultCurrency.Create(data.Currency),
                Issuer = ResultIssuer.Create(data.Issuer)
            };
        }
    }
}