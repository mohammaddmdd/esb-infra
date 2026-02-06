using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Core.CreateToGrantLoan.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ESBResult ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, List items = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(isSuccess, items)
            }.ToJson();
        }
    }
    public class ESBResult
    {
        public string FileStatus { get; set; }
        public string Number { get; set; }
    }
    public class Result : ESBResult
    {
        public string Title { get; set; }
        public string InstallmentCount { get; set; }
        public string CurrencyName { get; set; }
        public string DebtAmount { get; set; }
        public string RemainingMainAmount { get; set; }
        public string CustomerName { get; set; }
        public string CustomerNumber { get; set; }
        public string FileState { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string VoojoohCreditorAccountNumber { get; set; }
        public static ESBResult Set(bool isSuccess, List items)
        {
            if (items == null)
                return null;

            var item = items.SearchLoanFileVO.FirstOrDefault();
            if (isSuccess)
            {
                return new Result
                {
                    Title = item.Title,
                    Number = item.Number,
                    InstallmentCount = item.InstallmentCount,
                    CurrencyName = item.CurrencyName,
                    DebtAmount = item.DebtAmount,
                    RemainingMainAmount = item.RemainingMainAmount,
                    CustomerName = item.CustomerName,
                    CustomerNumber = item.CustomerNumber,
                    FileState = item.FileState,
                    FileStatus = item.FileStatus,
                    CurrencySwiftCode = item.CurrencySwiftCode,
                    VoojoohCreditorAccountNumber = item.VoojoohCreditorAccountNumber
                };
            }
            else
            {
                if (string.IsNullOrEmpty(item.FileStatus) && string.IsNullOrEmpty(item.Number))
                {
                    return null;
                }
                else
                {
                    return new ESBResult
                    {
                        FileStatus = item.FileStatus,
                        Number = item.Number,
                    };
                }
            }
        }
    }
}