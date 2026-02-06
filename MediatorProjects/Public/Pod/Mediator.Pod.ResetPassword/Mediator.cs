using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;
namespace Mediator.Pod.ResetPassword
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);            
            var podToken = dispatcherMessage.GetExtraValue<string>("PodToken");
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { podToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new string[] { podToken };

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result;
            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

            if (model.error.errorMsg == "Authorization has been denied for this request.")
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var key = mediatorOptions["TopUpUsername"] + "-TopUpToken";
                await cacheService.DeleteKey(key);
                //return to previous mediator 
                dispatcherMessage.MediatorIndex--;
                return;
            }

            if (model.status == "200")
            {
                var message = await requestManager.GetResultMessageByRsCode(1);
                result = SetSuccessfulResult(message.FaMessage, message.RsCode);
            }
            else
                result = SetUnSuccessfulResult(model.error.errorMsg, 1197);

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetSuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
            }.ToJson();

        }
        private string SetUnSuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();

        }
    }
}
