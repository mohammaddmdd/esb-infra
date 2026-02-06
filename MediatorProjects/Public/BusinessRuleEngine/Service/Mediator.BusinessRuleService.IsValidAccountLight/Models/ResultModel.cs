using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.BusinessRuleService.IsValidAccountLight.Models
{
    public class ResultModel
    {
        public static string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }
    }
}
