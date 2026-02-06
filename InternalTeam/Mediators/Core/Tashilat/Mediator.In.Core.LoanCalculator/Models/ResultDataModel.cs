using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.LoanCalculator.Models
{
    public class ResultDataModel
    {
        public List<CalculatorIns> InstallmentList { get; set; }
        public string LoanTypeCode { get; set; }
        public string MainAmount { get; set; }
        public string Duration { get; set; }
        public string InstallmentCount { get; set; }
        public string PaymentTypeCode { get; set; }
        public string TotalInterest { get; set; }
        public string MainAndInterest { get; set; }
        public string EndDate { get; set; }
        public string IncomeAmount { get; set; }
        public string InterestRate { get; set; }

        public static ResultDataModel Set(LoanCalculatorServiceReturnVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                InstallmentList = responseModel.InstallmentList?.CalculatorInsVO?.Select(r => new CalculatorIns
                {
                    Amount = r.Amount,
                    DeliveryDate = r.DeliveryDate,
                    Interest = r.Interest
                }).ToList(),
                LoanTypeCode = responseModel.LoanTypeCode,
                MainAmount = responseModel.MainAmount,
                Duration = responseModel.Duration,
                InstallmentCount = responseModel.InstallmentCount,
                PaymentTypeCode = responseModel.PaymentTypeCode,
                TotalInterest = responseModel.TotalInterest,
                MainAndInterest = responseModel.MainAndInterest,
                EndDate = responseModel.EndDate,
                IncomeAmount = responseModel.IncomeAmount,
                InterestRate = responseModel.InterestRate
            };
        }
    }
    public class CalculatorIns
    {
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string DeliveryDate { get; set; }
    }
}

