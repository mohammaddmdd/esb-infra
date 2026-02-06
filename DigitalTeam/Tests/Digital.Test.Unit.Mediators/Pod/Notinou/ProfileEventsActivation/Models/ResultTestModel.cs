using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.ProfileEventsActivation.Models
{
    internal class ResultTest
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        internal static ResultTest Create(Message message, ResponseTest response)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == RsCodeResource.SuccessResult.ToSafeInt(),
                ResultData = ResultDataTest.Create(response)
            };
        }
    }
}
