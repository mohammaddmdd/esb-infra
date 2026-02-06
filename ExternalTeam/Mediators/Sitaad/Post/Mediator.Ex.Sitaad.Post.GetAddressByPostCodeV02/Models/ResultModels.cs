using ResultData=Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models
{

    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<JObject> ResultData { get; set; }

        public static Result Set(Message message, List<JObject> responseObj = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseObj
            };
        }
    }
}
