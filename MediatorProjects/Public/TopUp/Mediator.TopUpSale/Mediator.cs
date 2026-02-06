using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;
using System.Text;

namespace Mediator.TopUpSale
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestModel = requestContent.JsonDeserialize<RequestModel>();
            var saleId = requestModel.SaleId;
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
              {"SaleID",saleId},
            };

            var topUpToken = dispatcherMessage.GetExtraValue<string>("TopUpToken");
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { topUpToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new string[] { topUpToken };

            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result;
            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<TopUpSaleResponse>();

            if (model.Message == "Authorization has been denied for this request.")
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var key = mediatorOptions["TopUpUsername"] + "-TopUpToken";
                await cacheService.DeleteKey(key);
                //return to previous mediator 
                dispatcherMessage.MediatorIndex--;
                return;
            }
            if (model.ResultCode == "0" && model.TransactionID != null)
            {
                var message = await requestManager.GetResultMessageByRsCode(1);
                result = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    TransactionId = model.TransactionID,
                    SaleId = model.SaleID  
                }.ToJson();
            }
            else
                result = new
                {
                    IsSuccess = false,
                    RsCode = 1197,
                    Message = model.ErrorMsg,
                }.ToJson();

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
