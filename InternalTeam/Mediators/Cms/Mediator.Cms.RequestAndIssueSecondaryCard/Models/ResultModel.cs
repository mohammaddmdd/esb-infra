using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Cms.RequestAndIssueSecondaryCard.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Cms.RequestAndIssueSecondaryCard.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
        public static string Create(Message message, EmbossFileResponseVO response = null)
        {
            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataModel.Create(response),
            }.ToJson();
        }
    }
}
