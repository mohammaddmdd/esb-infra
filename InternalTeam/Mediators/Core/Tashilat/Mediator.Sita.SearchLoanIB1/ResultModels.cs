using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sita.SearchLoanIB1
{
    public interface IResultModel
    {

    }
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<IResultModel> ResultData { get; set; }

        public static ResultModel Set(Message message, List<IResultModel> model)
        {
            return new ResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = model
            };
        }
    }
    public class SuccessResultModel : SearchLoanFileVOBase, IResultModel
    {
        public static SuccessResultModel Set(SearchLoanFileVO model)
        {

            if (model == null)
            {
                return null;
            }
            else
            {
                return new SuccessResultModel
                {
                    Number = model.Number,
                    Title = model.Title,
                    RequestDate = model.RequestDate,
                    GrantDate = model.GrantDate,
                    EndDate = model.EndDate,
                    InstallmentCount = model.InstallmentCount,
                    LoanTypeCode = model.LoanTypeCode,
                    LoanTypeName = model.LoanTypeName,
                    ApprovedAmount = model.ApprovedAmount,
                    TotalDebtAmount = model.TotalDebtAmount,
                    DebtAmount = model.DebtAmount,
                    CurrencyName = model.CurrencyName,
                    CurrencySwiftCode = model.CurrencySwiftCode,
                    FileState = model.FileState,
                    FileStatus = model.FileStatus,
                    RemainingMainAmount = model.RemainingMainAmount,
                    CustomerName = model.CustomerName
                };
            }
        }
    }
    public static class DictionaryGetValue
    {
        public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue defaultValue = default(TValue))
        {
            TValue value;
            return dict.TryGetValue(key, out value) ? value : defaultValue;
        }
    }
}
