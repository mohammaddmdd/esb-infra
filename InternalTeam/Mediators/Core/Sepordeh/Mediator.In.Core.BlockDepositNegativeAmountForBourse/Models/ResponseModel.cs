using Newtonsoft.Json;

namespace Mediator.In.Core.BlockDepositNegativeAmountForBourse.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
    }


    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public int BrokerId { get; set; }
        public int State { get; set; }
    }
}