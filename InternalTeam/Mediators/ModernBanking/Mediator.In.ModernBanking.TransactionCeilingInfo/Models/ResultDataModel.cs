using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.TransactionCeilingInfo.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(List<ResponseModel> response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.Select(item => new ResultData
                {
                    Action = item?.Action,
                    Currency = item?.Currency,
                    PeriodType = item?.PeriodType,
                    AllowableAmount = item?.AllowableAmount,
                    SumAmount = item?.SumAmount,
                    RemainAmount = item?.RemainAmount,
                    SourceTransfer = new TransferModel
                    {
                        Type = item?.SourceTransfer?.Type,
                        Value = item?.SourceTransfer?.Value
                    },
                    DestTransfer = new TransferModel
                    {
                        Type = item?.DestTransfer?.Type,
                        Value = item?.DestTransfer?.Value
                    }
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string Action { get; set; }
        public TransferModel SourceTransfer { get; set; }
        public TransferModel DestTransfer { get; set; }
        public string Currency { get; set; }
        public string PeriodType { get; set; }
        public string AllowableAmount { get; set; }
        public string SumAmount { get; set; }
        public string RemainAmount { get; set; }
    }

    public class TransferModel
    {
        public string Type { get; set; }
        public string Value { get; set; }
    }
}
