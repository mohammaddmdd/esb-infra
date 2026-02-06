using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.UsageCode.Models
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
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public int? UsageCode { get; set; }
        public string UsageTitle { get; set; }
        public string CentralInsuranceCode { get; set; }
        public List<NoeVasileh> VehicleTypeList { get; set; }
        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(x => new Result
            {
                UsageCode = x?.MoredEstefadehID,
                UsageTitle = x?.MoredEstefadeh,
                CentralInsuranceCode = x?.CentInsurCode,
                VehicleTypeList = x.NoeVasilehList?.Select(x => new NoeVasileh
                {
                    VehicleType = x?.NoeVasilehID
                }).ToList()
            }).ToList();
        }
    }
    public class NoeVasileh
    {
        public int? VehicleType { get; set; }
    }
}

