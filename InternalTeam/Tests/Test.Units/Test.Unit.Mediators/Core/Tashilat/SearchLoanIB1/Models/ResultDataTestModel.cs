using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Models
{ 
    public class ResultDataTestModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<Result> ResultData { get; set; }

    }

    public class Result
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
        public string FileStatus { get; set; }
        public string RemainingMainAmount { get; set; }
        public string DiscountAmount { get; set; }
        public string LifeInsuranceDiscountAmount { get; set; }
        public string CustomerName { get; set; }
        public string TotalDebtAmount { get; set; }
        public string IsPayed { get; set; }
        public string RsCode { get; set; }
        public string TransactionCode { get; set; }
        public string OtherValues { get; set; }
        public string ErrorMessage { get; set; }
        public string ResponseTimeMillis { get; set; }
        public string RequestDateTime { get; set; }
        public string ResponseDateTime { get; set; }
        public string ManualId { get; set; }
    }
}
