using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
namespace Mediator.In.Cms.ChangePinByUser.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
            }.ToJson();
        }
    }
}
