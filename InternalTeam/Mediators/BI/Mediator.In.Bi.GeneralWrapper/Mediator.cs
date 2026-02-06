using Mediator.In.Bi.GeneralWrapper.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Bi.GeneralWrapper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var input = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Dictionary<string, string>>();
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>();
                foreach (var item in input)
                {
                    if (!string.IsNullOrEmpty(item.Value))

                        dispatcherMessage.EndPointModel.QueryStrings.Add(item.Key, item.Value);
                }
                dispatcherMessage.EndPointModel.EndPointUri += "key:" + dispatcherMessage.ApiOptions["In-BI-Apikey"];
                dispatcherMessage.EndPointModel.EndPointUri += "/" + dispatcherMessage.StaticValues["ReportGUID"];
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                if (response.IsSuccess.HasValue && response.RsCode.HasValue)
                {
                    logger.LogDebug("EsbNormalResponseModel"); 
                    return; 
                }


                if ((!string.IsNullOrEmpty(response.message) && !string.IsNullOrEmpty(response.errorMessage)) || !response.Report.AnyNotNull())
                {
                    // failed
                    var message = await requestManager.GetThirdPartyResultMessages("BI", response.errorMessage);
                    dispatcherMessage.EndPointResponse = ResultModel.CreateFailed(message.RsCode.ToString(),
                        !string.IsNullOrEmpty(response.errorMessage) ? response.errorMessage : message.FaMessage); 

                }
                else
                {
                    var firstRecord = (JObject)response.Report.First();
                    var codeExists = firstRecord.TryGetValue("ErrorCode", out var code);
                    var msgExists = firstRecord.TryGetValue("ErrorMsg", out var errormsg);
                    if (codeExists || msgExists)
                    {
                        //set failed 
                        dispatcherMessage.EndPointResponse = ResultModel.CreateFailed(code.ToSafeString(), errormsg.ToSafeString());
                    }
                    else
                    {
                        //set Success 
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.CreateSuccess(message, response);
                    }
                }

                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhandeledOutflowCatch", ex);
                throw new MediatorException("UnhandeledOutflowCatch", 0);
            }
        }
    }



}