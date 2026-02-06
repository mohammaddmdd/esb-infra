using Mediator.In.Bi.InquiryScoreTheRelationship.Models;
using Microsoft.Extensions.Logging;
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
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Bi.InquiryScoreTheRelationship
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                OutputRequest.Create(inputRequest, dispatcherMessage, logger);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                if (response == null)
                    throw new MediatorException("InquiryScoreTheRelationshipResponseIsNull", 0);

                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    if (response.Report != null && response.Report.Any() && response.Report?.FirstOrDefault().ErrorCode == "0")
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                    }
                    else if (response.Report != null && response.Report.Any() && response.Report?.FirstOrDefault().ErrorCode != "0" && response.Report?.FirstOrDefault().ErrorDesc != null)
                    {
                        message = await requestManager.GetResultMessageByRsCode(0);
                        message.FaMessage = response.Report?.FirstOrDefault().ErrorDesc;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}