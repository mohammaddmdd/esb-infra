using System.Collections.Generic;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Models
{
    public class GetCardPansOfAccountNumbersStartResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ResultModel> ResultData { get; set; }

        public class ResultModel
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; }
            public int RsCode { get; set; }
            public ResultDataModel ResultData { get; set; }

            public class ResultDataModel
            {
                public string DepositNumber { get; set; }
                public string IbanNumber { get; set; }
            }
        }
    }
}