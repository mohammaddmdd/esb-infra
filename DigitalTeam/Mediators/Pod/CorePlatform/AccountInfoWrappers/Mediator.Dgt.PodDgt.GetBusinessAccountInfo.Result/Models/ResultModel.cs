using Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models.ResponseModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }


        public static ResultModel Create(SerachRealCustomerResult response)
        {
            return new ResultModel()
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = null
            };
        }
    }
}
