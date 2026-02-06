using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.AssuranceSearchCms
{
    class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }

    }
    class ResultData
    {
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        public string AssuranceType { get; set; }
        public string AssurancePrice { get; set; }
        public string MortgageDate { get; set; }
        public string MortgageDuration { get; set; }
        public string RemainingPrice { get; set; }
        public bool IsSpecial { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string AssuranceTypeCode { get; set; }
        public List<AssuranceUsage> AssuranceUsages { get; set; }
    }
    class AssuranceUsage
    {
        public string System { get; set; }
        public string Identifier { get; set; }
    }
}
