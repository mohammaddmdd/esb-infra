using ResultData = Mediator.Ex.Sitaad.Barat.Token.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Barat.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Barat.Token.Shared;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.Barat.Token.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItems> ErrorList { get; set; }

        public static Result Create(Message message, RedisData redisData)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.SetFromRedis(redisData)
            };
        }

        public static Result Create(Message message, InnerData response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = response != null ? ResultData.SetFromResponse(response) : null
            };
        }
    }
}
