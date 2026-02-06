using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.InsuranceCompany.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        public static string Set(Message message, List<ResponseModel> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel == null ? null : Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public int InsuranceCompanyCode { get; set; }
        public string InsuranceCompanyName { get; set; }
        public int? CentralInsuranceCode { get; set; }
        
        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel.Select(x => new Result
            {
                InsuranceCompanyCode = x.InsuranceCompanyCode,
                InsuranceCompanyName = x.InsuranceCompanyName,
                CentralInsuranceCode = x.CentralInsuranceCode,
            }).ToList();
        }
    }
}
