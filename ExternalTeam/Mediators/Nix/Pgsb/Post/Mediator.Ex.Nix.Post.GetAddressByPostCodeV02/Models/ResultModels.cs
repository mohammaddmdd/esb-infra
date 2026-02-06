using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Models
{

    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<JObject> ResultData { get; set; }

        public static Result Set(Message message, bool isSuccess, List<JObject> responseObj = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = isSuccess,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseObj
            };
        }
    }
}
