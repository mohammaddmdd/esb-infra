using System.Collections.Generic;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        public List<ResultDataModel> ResultData { get; set; }
    }

    public class ResultDataModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public InnerResultDataModel ResultData { get; set; }
    }

    public class InnerResultDataModel
    {
        public string DepositNumber { get; set; }
        public string IbanNumber { get; set; }
    }
}