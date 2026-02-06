using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Cbi.PodIbanInquiry.Result.Models
{
    public class EsbResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static EsbResult Create(PodResponse response, string originalKey)
        {
            return new EsbResult()
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = ResultData.Set(response, originalKey),
            };
        }
    }
}
