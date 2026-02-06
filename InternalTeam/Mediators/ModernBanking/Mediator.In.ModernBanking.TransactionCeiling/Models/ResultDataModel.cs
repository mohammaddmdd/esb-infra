using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.TransactionCeiling.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(List<ResponseModel> responseModel)
        {
            if (responseModel == null || !responseModel.Any())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel
                .Select(item => new ResultData
                {
                    Action = item.Action,
                    SourceTransfer = new TransferModel
                    {
                        Type = item.SourceTransfer.Type,
                        Value = item.SourceTransfer.Value
                    },
                    DestTransfer = new TransferModel
                    {
                        Type = item.DestTransfer.Type,
                        Value = item.DestTransfer.Value
                    },
                    Currency = item.Currency,
                    PeriodType = item.PeriodType,
                    AllowableAmount = item.AllowableAmount,
                    SumAmount = item.SumAmount,
                    RemainAmount = item.RemainAmount
                })
                .ToList()
            };
        }

        public static List<ErrorItem> GenerateErrorListItem(ErrorModel errorModel)
        {
            if (errorModel == null || errorModel.Validations == null)
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var validation in errorModel.Validations)
            {
                foreach (var item in validation.Value)
                {
                    var paramName = validation.Key?.Split('.').ToList();
                    string newParamPath;
                    if (paramName.FirstOrDefault().ToLower().Equals("input", System.StringComparison.InvariantCultureIgnoreCase))
                    {
                        paramName.RemoveAt(0);
                        newParamPath = string.Join(".", paramName);
                    }
                    else
                    {
                        newParamPath = validation.Key;
                    }

                    errorItems.Add(new ErrorItem { Code = 1038, Desc = item, ParamPath = newParamPath, ParamName = paramName.LastOrDefault() });
                }
            }
            return errorItems;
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
        public int Type { get; set; }
        public string Value { get; set; }
    }
}