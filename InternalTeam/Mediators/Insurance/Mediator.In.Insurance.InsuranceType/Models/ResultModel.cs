using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Insurance.InsuranceType.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        public static string Set(Message message, List<ResponseModel> responseModel=null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData= responseModel==null?null: Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public string Code { get; set; }
        public int? AnvaBimehID { get; set; }
        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(x => new Result
            {
                Code = x?.Code,
                AnvaBimehID = x?.AnvaBimehID,
            }).ToList();
        }
    }
}
