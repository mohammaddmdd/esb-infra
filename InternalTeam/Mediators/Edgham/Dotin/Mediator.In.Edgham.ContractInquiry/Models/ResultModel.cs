using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Edgham.ContractInquiry.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(bool isSuccess, int rsCode, string message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = message,
                ResultData = ResultDataModel.Set(responseModel)
            }.ToJson();
        }

        public class ResultDataModel
        {
            public string BankExclusiveStatusCode { get; set; }
            public string BankExclusiveStatusName { get; set; }
            public string TransactionDate { get; set; }
            public List<Data> Result { get; set; }
            public static ResultDataModel Set(ResponseModel responseModel)
            {
                if (responseModel == null)
                    return null;

                return new ResultDataModel
                {
                    BankExclusiveStatusCode = responseModel.BankExclusiveStatusCode,
                    BankExclusiveStatusName = responseModel.BankExclusiveStatusName,
                    TransactionDate = responseModel.Time,
                    Result = responseModel.Data
                };
            }
        }
    }
}
