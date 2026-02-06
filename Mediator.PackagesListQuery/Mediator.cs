using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;
using System.Collections.Generic;

namespace Mediator.PackagesListQuery
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var model = requestContent.JsonDeserialize<RequestModel>();

            if (IsBadRequest(model))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                var result = SetUnSuccessfulResult(message.FaMessage, message.RsCode);
                dispatcherMessage.EndPointResponse = result;
            }
            else
            {
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                  {"Operator",model.Operator},
                };

                var topUpToken = dispatcherMessage.GetExtraValue<string>("TopUpToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { topUpToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { topUpToken };
            }

            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";

        }
        private bool IsBadRequest(RequestModel model)
        {
            return
                !System.Enum.IsDefined(typeof(OperatotType), model.Operator);
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result;
            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

            if (model.Message == "Authorization has been denied for this request.")
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var key = mediatorOptions["TopUpUsername"] + "-TopUpToken";
                await cacheService.DeleteKey(key);
                //return to previous mediator 
                dispatcherMessage.MediatorIndex--;
                return;
            }

            if (model.Result == "0")
            {
                var message = await requestManager.GetResultMessageByRsCode(1);
                result = SetSuccessfulResult(message.FaMessage, message.RsCode, model.PackageList);
            }
            else
                result = SetUnSuccessfulResult(model.ErrorMsg, 1197);

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetSuccessfulResult(string message, int rsCode, List<InternetPackageViewModel> list)
        {
            List<object> objList = new List<object>();
            foreach (var internetPackage in list)
            {
                objList.Add(new
                {
                    internetPackage.Bestseller,
                    internetPackage.Daily_Capacity,
                    internetPackage.IsSpecial,
                    internetPackage.IsNew,
                    internetPackage.Name,
                    internetPackage.Nightly_Capacity,
                    internetPackage.Other_privilege,
                    internetPackage.PACKAGE_COST,
                    internetPackage.PACKAGE_DESC,
                    internetPackage.PACKAGE_TYPE,
                    internetPackage.Period,
                    internetPackage.SystemName,
                    internetPackage.Systems
                });
            }
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                InternetPackageList = objList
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
    enum OperatotType
    {
        MCI,
        TAL,
        RAY
    }
}
