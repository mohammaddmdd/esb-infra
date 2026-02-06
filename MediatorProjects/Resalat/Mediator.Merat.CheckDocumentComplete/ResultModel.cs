using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Merat.CheckDocumentComplete
{
    public class BaseResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

    }

    class SuccessResult : BaseResult
    {
        public ResultData ResultData { get; set; }
    }

    class ResultData  
    {
        public string Name { get; set; }
        public string FamilyName { get; set; }
        public string NationalId { get; set; }
        public string DebtCeiling { get; set; }
        public string RepayMonthlyInstallment { get; set; }
        public string DebtCelingExpired { get; set; }
        public string RepayMonthlyInstallmentExpired { get; set; }
        public string ShamsiDate { get; set; }
    }

    class FailedResult : BaseResult
    {
    }
}
