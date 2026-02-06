using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Bi.AccountValidationPas.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == 1? ResultData.Set(responseModel):null
            }.ToJson();
        }
    }
    public class ResultData
    {
        public List<ResultDataModel> Result { get; set; }
       public static ResultData Set(ResponseModel responseModel)
        {
            return new ResultData { Result = ResultDataModel.Set(responseModel) };
        }
    }
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string Response { get; set; }
        public static List<ResultDataModel> Set(ResponseModel responseModel)
        {
            return responseModel?.Report?.Select(x => new ResultDataModel
            {
                DepositNumber = x.DEPOSIT_NUMBER,
                Response = x.RESPONSE

            }).ToList();
        }
    } 
}