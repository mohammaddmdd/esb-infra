using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetBillStructureForDeposite.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, string transferMoneyBillStructure = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(transferMoneyBillStructure)
            }.ToJson();
        }
    }
    public class Result
    {
        public string TransferMoneyBillStructure { get; set; }

        public static Result Set(string transferMoneyBillStructure)
        {
            return string.IsNullOrEmpty(transferMoneyBillStructure) ? null : new Result { TransferMoneyBillStructure = transferMoneyBillStructure };
        }
    }
}

