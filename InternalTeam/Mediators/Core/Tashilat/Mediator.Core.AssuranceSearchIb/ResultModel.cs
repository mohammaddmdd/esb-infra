using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.AssuranceSearchIb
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
        public string AssurancePrice { get; set; }
        public string MortgagePrice { get; set; }
        public string UsedMortgagePrice { get; set; }
        public string BranchCode { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string AssuranceType { get; set; }
        public string AssuranceTypeCode { get; set; }
    }

}
