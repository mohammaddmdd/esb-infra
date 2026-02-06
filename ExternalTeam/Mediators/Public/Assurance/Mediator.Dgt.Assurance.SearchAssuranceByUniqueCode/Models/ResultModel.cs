using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels;

namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Envelope data)
        {
            if (message == null)
                return null;
            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(data?.Body?.CIIWSPolicyUniqeCodeResponse?.CIIWSPolicyUniqeCodeResult?.Policy)
            };
        }
    }
}
