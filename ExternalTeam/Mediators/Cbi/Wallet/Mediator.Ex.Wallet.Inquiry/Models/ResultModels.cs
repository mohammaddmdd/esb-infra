
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.Wallet.Inquiry.Models.SubModels.ResultData;

namespace Mediator.Ex.Wallet.Inquiry.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public static Result Create(Message message, List<Response> response)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(response)
            };
        }
    }
}
