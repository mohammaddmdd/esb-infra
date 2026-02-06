using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;

namespace Mediator.InternetPackReserve
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestModel = requestContent.JsonDeserialize<RequestModel>();
            if (IsBadRequest(requestModel))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                var result = SetUnSuccessfulResult(message.FaMessage, message.RsCode);
                dispatcherMessage.EndPointResponse = result;
            }
            else
            {
                var topUpToken = dispatcherMessage.GetExtraValue<string>("TopUpToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { topUpToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { topUpToken };
            }

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<TopupReserveResponse>();

            if (model.Message == "Authorization has been denied for this request.")
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var key = mediatorOptions["TopUpUsername"] + "-TopUpToken";
                await cacheService.DeleteKey(key);

                //return to previous mediator 
                dispatcherMessage.MediatorIndex--;
                return;
            }
            string result;
            if (model.ResultCode == 0 && string.IsNullOrEmpty(model.Message))
            {
                var message = await requestManager.GetResultMessageByRsCode(1);
                result = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    model.SaleId
                }.ToJson();

            }
            else
            {
                result = SetUnSuccessfulResult(model.ErrMsg, 1197);
                logger.LogWarning(new EventId(41, "MediatorLogOutPut"), $"Mediator output Content: {model.ToJson()}");
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private bool IsBadRequest(RequestModel model)
        {
            return
                model.CardType.ToSafeInt() < 0 || model.CardType.ToSafeInt() > 9 ||
                (!System.Enum.IsDefined(typeof(OperatotType), model.Operator)) ||
                string.IsNullOrWhiteSpace(model.PhoneNumber) ||
                model.PhoneNumber.Length != 11 ||
                string.IsNullOrWhiteSpace(model.Amount);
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
    enum OperatotType
    {
        MCI,
        TAL,
        RAY
    }
}
