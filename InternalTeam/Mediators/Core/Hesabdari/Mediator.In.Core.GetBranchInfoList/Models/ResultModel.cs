using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetBranchInfoList.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, List<BranchesInfoServiceVO> responseModel = null)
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
        public string BranchCode { get; set; }

        public string BranchName { get; set; }

        public string PhoneNumber { get; set; }

        public string SamCode { get; set; }

        public string PostalCode { get; set; }

        public string Address { get; set; }
        public string SwiftCode { get; set; }

        public static List<Result> Set(List<BranchesInfoServiceVO> responseModel)
        {
            return responseModel?.Select(item => new Result
            {
                BranchCode = item.BranchCode,
                BranchName = item.BranchName,
                PhoneNumber = item.PhoneNumber,
                SamCode = item.SamCode,
                PostalCode = item.PostalCode,
                Address = item.Address, 
                SwiftCode = item.SwiftCode,
            }).ToList();
        }
    }
}
