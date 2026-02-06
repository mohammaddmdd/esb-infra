using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.SearchLoanIB1.Models
{

    public class ResultData
    {
        public string Number { get; set; }
        public string Title { get; set; }
        public string RequestDate { get; set; }
        public string GrantDate { get; set; }
        public string EndDate { get; set; }
        public string InstallmentCount { get; set; }
        public string LoanTypeCode { get; set; }
        public string LoanTypeName { get; set; }
        public string ApprovedAmount { get; set; }
        public string DebtAmount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string FileState { get; set; }
        public string RemainingMainAmount { get; set; }
        public string DiscountAmount { get; set; }
        public string LifeInsuranceDiscountAmount { get; set; }
        public string CustomerName { get; set; }
        public string TotalDebtAmount { get; set; }
        public string FileStatus { get; set; }
        public string IsPayed { get; set; }
    }

    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public static ResultDataModel Create(List<SearchLoanFileVO> response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.Select(x => new ResultData
                {
                    Number = x.Number,
                    Title = x.Title,
                    RequestDate = x.RequestDate,
                    GrantDate = x.GrantDate,
                    EndDate = x.EndDate,
                    InstallmentCount = x.InstallmentCount,
                    LoanTypeCode = x.LoanTypeCode,
                    LoanTypeName = x.LoanTypeName,
                    ApprovedAmount = x.ApprovedAmount,
                    DebtAmount = x.DebtAmount,
                    CurrencyName = x.CurrencyName,
                    CurrencySwiftCode = x.CurrencySwiftCode,
                    FileState = x.FileState,
                    FileStatus = x.FileStatus,
                    RemainingMainAmount = x.RemainingMainAmount,
                    DiscountAmount = x.DiscountAmount,
                    LifeInsuranceDiscountAmount = x.LifeInsuranceDiscountAmount,
                    CustomerName = x.CustomerName,
                    TotalDebtAmount = x.TotalDebtAmount,
                    IsPayed = x.IsPayed,
                }).ToList()
            };
        }
    }
}