using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.OfflineTransferReport.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.Items
                .Select(item => new ResultData
                {
                    Id = item.Id,
                    SourceDepositNumber = item.SourceDepositNumber,
                    CommitssionDepositNumber = item.CommitssionDepositNumber,
                    ReturnDepositNumber = item.ReturnDepositNumber,
                    TotalAmount = item.TotalAmount,
                    TransactionCount = item.TransactionCount,
                    CreationDateTime = item.CreationDateTime,
                    UniqueNumber = item.UniqueNumber,
                    Status = item.Status,
                    BankerComment = item.BankerComment,
                    BranchCode = item.BranchCode,
                    BranchName = item.BranchName,
                    DocumentId = item.DocumentId
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string Id { get; set; }
        public string SourceDepositNumber { get; set; }
        public string CommitssionDepositNumber { get; set; }
        public string ReturnDepositNumber { get; set; }
        public string TotalAmount { get; set; }
        public string TransactionCount { get; set; }
        public string CreationDateTime { get; set; }
        public string UniqueNumber { get; set; }
        public string Status { get; set; }
        public string BankerComment { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string DocumentId { get; set; }
    }
}