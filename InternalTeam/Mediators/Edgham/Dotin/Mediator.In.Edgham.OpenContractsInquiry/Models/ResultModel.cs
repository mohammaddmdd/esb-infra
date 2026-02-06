using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Edgham.OpenContractsInquiry.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(bool isSuccess, int rsCode, string message, ResponseModel resultDataModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = message,
                ResultData = isSuccess ? ResultDataModel.Set(resultDataModel) : null
            }.ToJson();
        }
    }
    public class ResultDataModel
    {
        public string BankExclusiveStatusCode { get; set; }
        public string BankExclusiveStatusName { get; set; }
        public string TransactionDate { get; set; }
        public List<Data> Result { get; set; }
        public static ResultDataModel Set(ResponseModel resultDataModel)
        {
            if (resultDataModel == null)
                return null;
            return new ResultDataModel
            {
                BankExclusiveStatusCode = resultDataModel?.BankExclusiveStatusCode,
                BankExclusiveStatusName = resultDataModel?.BankExclusiveStatusName,
                TransactionDate = resultDataModel?.Time,
                Result = resultDataModel?.Data
            };
        }
    }
}



