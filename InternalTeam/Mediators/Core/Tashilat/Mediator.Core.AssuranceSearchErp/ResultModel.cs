using System.Collections.Generic;

namespace Mediator.Core.AssuranceSearchErp
{
    class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ResultData> ResultData { get; set; }

    }
    class ResultData
    {
        public string Serial { get; set; }
        public string AssuranceTypeCode { get; set; }
        public string AssuranceTypeName { get; set; }
        public string AssurancePrice { get; set; }
        public string MortgagePrice { get; set; }
        public string RemainingPrice { get; set; }
        public string UsedMortgagePrice { get; set; }
        public string ActualUsedMortgagePrice { get; set; }
        public string MortgageDuration { get; set; }
        public string EstateMainPlaqueNumber { get; set; }
        public string EstateSecondaryPlaqueNumber { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string CreateDate { get; set; }

    }
}
