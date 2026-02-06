using Mediator.In.Bi.AccountBalanceHistory.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Bi.AccountBalanceHistory
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.EndPointModel.EndPointUri += "key:" + dispatcherMessage.ApiOptions["In-BI-Apikey"];
                dispatcherMessage.EndPointModel.EndPointUri += "/" + dispatcherMessage.StaticValues["ReportGUID"];
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhadeledInflowExc", ex);
                throw new MediatorException("UnhadeledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode && !string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    if (response.Report.AnyNotNull())
                    {
                        var hasError = response.Report.Where(r => !string.IsNullOrEmpty(r.errorCode)).Any();
                        if (hasError)
                        {
                            //set failed 
                            var message = await requestManager.GetThirdPartyResultMessages("BI", response.Report.FirstOrDefault()?.errorCode);

                            if (!string.IsNullOrEmpty(response.Report.FirstOrDefault()?.errorMsg))
                                message.FaMessage = response.Report.FirstOrDefault()?.errorMsg;

                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                        else
                        {
                            //Set Success
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message,response);
                        }

                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(3993);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);

                        //set failed 
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);

                    //set failed 
                }
                dispatcherMessage.ContentType = "application/json";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhadeledOutflowExc", ex);
                throw new MediatorException("UnhadeledOutflowExc", 0);
            }
        }
    }
}
