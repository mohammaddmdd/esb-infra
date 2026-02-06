using System.Collections.Generic;

namespace Mediator.In.Bi.BatchInquiryCardTransaction.Start.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string CustomerNumber { get; set; }
        public List<ResultData> ResultData { get; set; }
    }

    public class ResultData
    {
        public string CardNumber { get; set; }
        public string MainDepositNumber { get; set; }
        public List<string> SubAccountNumbers { get; set; }
        public bool ReadyToDeliver { get; set; }
        public string HasPhysicalCard { get; set; }
        public string CardType { get; set; }
        public int State { get; set; }
        public string ChangeStateCause { get; set; }
    }
}
