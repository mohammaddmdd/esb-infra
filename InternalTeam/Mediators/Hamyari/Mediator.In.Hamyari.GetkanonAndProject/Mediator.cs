using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.In.Hamyari.GetkanonAndProject.Models;
using System.Collections.Generic;

namespace Mediator.In.Hamyari.GetkanonAndProject
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                
                
                ValidateRequest(requestModel);
               
                dispatcherMessage.EndPointModel.EndPointUri = string.Format(dispatcherMessage.EndPointModel.EndPointUri, requestModel.DepositNumber);

                AddHeaderItems(dispatcherMessage, requestModel);

                dispatcherMessage.ContentType = "application/json-patch+json";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException(exception.Message, 0);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string endpointResponse;
                Message message=new Message();
                ResponseModel responseModel=new ResponseModel();
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                     responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                     message = await requestManager.GetResultMessageByRsCode(1);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                     message = await requestManager.GetResultMessageByRsCode(815);
                
                else if (dispatcherMessage.StatusCode == HttpStatusCode.NotFound)
                     message = await requestManager.GetResultMessageByRsCode(1122);
                
                else if (dispatcherMessage.StatusCode == HttpStatusCode.NoContent)
                {
                    message = await requestManager.GetResultMessageByRsCode(2940);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                endpointResponse = message.RsCode == 1 ? ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel) : ResultModel.Set(false, message.FaMessage, message.RsCode);
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        
       

        #region Private methods

        private void ValidateRequest(RequestModel requestItem)
        {
            if ((string.IsNullOrEmpty(requestItem.CustomerNumber) && string.IsNullOrEmpty(requestItem.BankerCode)) ||
                (!string.IsNullOrEmpty(requestItem.CustomerNumber) && !string.IsNullOrEmpty(requestItem.BankerCode)))
                throw new MediatorException("Invalid Date", 1038,
                    new List<ErrorItem> { new ErrorItem { Code = 3154, Desc = "", ParamName = "CustomerNumber" },
                                          new ErrorItem { Code = 3154, Desc = "", ParamName = "BankerCode" }});

            if (!string.IsNullOrEmpty(requestItem.CustomerNumber) && string.IsNullOrEmpty(requestItem.PanelType))
                throw new MediatorException("Invalid Date", 1038,
                    new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "PanelType" } });
        }
        private static void AddHeaderItems(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("ClientIP"))
                dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
            else
                dispatcherMessage.RequestHeaders["ClientIP"] = new[] { dispatcherMessage.ClientIp };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("CustomerNumber"))
                dispatcherMessage.RequestHeaders.Add("CustomerNumber", new string[] { requestModel.CustomerNumber });
            else
                dispatcherMessage.RequestHeaders["CustomerNumber"] = new[] { requestModel.CustomerNumber };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("PanelType"))
                dispatcherMessage.RequestHeaders.Add("PanelType", new string[] { requestModel.PanelType });
            else
                dispatcherMessage.RequestHeaders["PanelType"] = new[] { requestModel.PanelType };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                dispatcherMessage.RequestHeaders.Add("BankerCode", new string[] { requestModel.BankerCode });
            else
                dispatcherMessage.RequestHeaders["BankerCode"] = new[] { requestModel.BankerCode };
        }
        #endregion
    }
}
