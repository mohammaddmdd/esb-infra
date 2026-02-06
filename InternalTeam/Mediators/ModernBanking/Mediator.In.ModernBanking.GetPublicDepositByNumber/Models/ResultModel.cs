using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.ModernBanking.GetPublicDepositByNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
       

        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = responseModel!=null? Result.Set(responseModel):null,
                
            }.ToJson();
        }
    }

    public class Result
    {
        public string Iban { get; set; }
        public string DepositNumber { get; set; }
        public string DepositName { get; set; }
       

        public static Result Set(ResponseModel responseModel)
        {
            return  new Result
            {
                Iban = responseModel.ShebaNumber,
                DepositNumber = responseModel.DepositNumber,
                DepositName = responseModel.DepositName 
            };
        }

        
    }

}

