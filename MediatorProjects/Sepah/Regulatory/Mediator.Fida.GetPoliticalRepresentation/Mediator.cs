using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Fida.GetPoliticalRepresentation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string jsonRequest = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            //dispatcherMessage.RequestHeaders.Add("Access-Control-Request-Method", new string[] { "" });
            var fidaToken = dispatcherMessage.GetExtraValue<string>("FidaToken");
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { fidaToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new string[] { fidaToken };
            dispatcherMessage.ContentType = "application/json; charset=utf-8";
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            var requestItem = jsonRequest.JsonDeserialize<RequestObject>();
            dispatcherMessage.EndPointModel.MethodName += "?id=" + requestItem.Id;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result = string.Empty;
            bool isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"][0].ToSafeBool();
            try
            {
                var notAuthorizedMessage = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseMessage>()?.Message;
                if (notAuthorizedMessage == "Authorization has been denied for this request.")
                {
                    await cacheService.DeleteKey("FidaToken");
                    //return to previous mediator 
                    dispatcherMessage.MediatorIndex--;
                    return;
                }
            }
            catch
            {
                if (isPure)
                    result = dispatcherMessage.EndPointResponse;
                else /*if (dispatcherMessage.EndPointResponse != null)*/
                {
                    ResponseObject responseObject = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseObject>();
                    var esbMessage = (await requestManager.GetResultMessageByRsCode(responseObject == null ? 0 : 1));
                    result = new
                    {
                        EndPointResponse = dispatcherMessage.EndPointResponse,
                        IsSuccess = responseObject == null ? false : true,
                        Message = esbMessage.FaMessage,
                        RsCode = esbMessage.RsCode,
                        ResultData = dispatcherMessage.EndPointResponse,
                    }.ToJson();
                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";

            }
        }
    }
}
