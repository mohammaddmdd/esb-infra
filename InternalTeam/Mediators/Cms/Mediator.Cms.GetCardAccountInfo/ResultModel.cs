using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.GetCardAccountInfo
{
     class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }

    }
    public class ResultData
    {
        public double CreditLimit { get; set; }
        public double CreditBalance { get; set; }
        public string ExpireDate { get; set; }
        public double MainDebitAmt { get; set; }
        public double Wage { get; set; }
        public double InterestDebitAmt { get; set; }
        public double SuspendDebitAmt { get; set; }
        public double TotalDebitAmt { get; set; }
        public double? MainFacilityAmt { get; set; }
        public double? InterestFacilityAmt { get; set; }
        public double? SurchargeFacilityAmt { get; set; }
        public double? TotalFacilityAmt { get; set; }
        public double? DiscountAmount { get; set; }
        public double? TotalPayableAmt { get; set; }
        public double? TotalPayableAmtWithoutDiscount { get; set; }
        public double? OverdueDebts { get; set; }
        public double? OverdueDebtsUntilFutureBill { get; set; }


    }
}
