using Mediator.In.Core.GuaranteeFileIssueDemandInquiryInfo.Wrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Core.GuaranteeFileIssueDemandInquiryInfo.Wrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {             
                var jsonResponseModel = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.GUARANTEEFILEISSUEDEMANDINQUIRYINFO").JsonDeserialize<ResultModel>();
                if (jsonResponseModel.RsCode == 1)
                {
                    if (jsonResponseModel.ResultData?.DemandStatus == "GUARANTEE_ISSUE_DEMAND_PAUSED")
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        dispatcherMessage.FlowState = true;
                    }
                    else
                    {
                        dispatcherMessage.FlowState = false;
                        var message = await requestManager.GetResultMessageByRsCode(4826);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.EndPointResponse = jsonResponseModel.ToJson();
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}


