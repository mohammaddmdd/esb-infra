using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchGuaranteedLoan.Models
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
                Result = responseModel.SearchLoanFileVO
                .Select(item => new ResultData
                {
                    Name = string.Format($"{item.Title}(ضامن)"),
                    Number = item.Number,
                    InstallmentCount = item.InstallmentCount.ToSafeDecimal(),
                    CurrencyName = item.CurrencyName,
                    DebtAmount = item.DebtAmount.ToSafeDecimal(),
                    RemainingMainAmount = item.RemainingMainAmount.ToSafeDecimal(),
                    CustomerName = item.CustomerName,
                    CustomerNumber = item.CustomerNumber,
                    CurrencySwiftCode = item.CurrencySwiftCode,
                    State = item.FileState,
                    FileStatus = item.FileStatus,
                    RequestDate = item.RequestDate,
                    Kind = item.LoanTypeName,
                    LoanTypeCode = item.LoanTypeCode,
                    ApprovedAmount = item.ApprovedAmount.ToSafeDecimal(),
                    TotalDebtAmount = item.TotalDebtAmount.ToSafeDecimal(),
                    GrantDate = item.GrantDate,
                    EndDate = item.EndDate,
                    StateNumber = GetLoanStateNumber(item.FileState),
                    IsMain = false
                })
                .ToList()
            };
        }

        private static int GetLoanStateNumber(string fileState)
        {
            return fileState switch
            {
                "درخواست تسهيلات" => 1,
                "تصويب تسهيلات" => 2,
                "دريافت وثايق" => 3,
                "صدور قرارداد" => 4,
                "دريافت سهم الشرکه" => 5,
                "تکميل پرونده" => 6,
                "پرداخت تسهيلات" => 7,
                "پرداخت پيش پرداخت" => 8,
                "دريافت پيش دريافت" => 9,
                "تسويه شده" => 10,
                "باطل شده" => 11,
                _ => 0,
            };
        }
    }

    public class ResultData
    {
        public string Name { get; set; }
        public string Number { get; set; }
        public decimal InstallmentCount { get; internal set; }
        public string CurrencyName { get; set; }
        public decimal DebtAmount { get; internal set; }
        public decimal RemainingMainAmount { get; set; }
        public string CustomerName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string State { get; set; }
        public string FileStatus { get; set; }
        public string RequestDate { get; set; }
        public string Kind { get; set; }
        public string LoanTypeCode { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal TotalDebtAmount { get; internal set; }
        public string GrantDate { get; internal set; }
        public string EndDate { get; internal set; }
        public int StateNumber { get; set; }
        public bool IsMain { get; internal set; }
    }
}