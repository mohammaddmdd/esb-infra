using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.InquiryOnlineDepositNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, CustomersDepositsInfoResultVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string DepositTypeNumber { get; set; }
        public static List<Result> Set(CustomersDepositsInfoResultVO responseModel)
        { 
            if (responseModel == null)
                return null;
            return responseModel.CustomersDepositsInfoVOList.CustomersDepositsInfoVO.Select(x =>
                  new Result
                  {

                      DepositNumber = x.DepositNumber,
                      Iban = x.DepositIBAN,
                      DepositTypeNumber = x.DepositTypeNumber,
                  }
                 ).ToList();
        }
    }
}