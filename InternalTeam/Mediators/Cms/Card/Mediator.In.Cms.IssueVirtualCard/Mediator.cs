using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.In.Cms.IssueVirtualCard.Models;
using Mediator.In.Cms.IssueVirtualCard.Helpers;
using Mediator.In.Cms.IssueVirtualCard.Shared;

namespace Mediator.In.Cms.IssueVirtualCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsSyncQueueRequest = true;

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

               await Validations.CheckTransactionIdFormat(dispatcherMessage, requestManager, inputRequestModel.TransactionId);

                var outputRequestModel = OutputRequestModel.CreateRequestModelContent(inputRequestModel);
                dispatcherMessage.QueueRequest = OutputRequestModel.CreateRequestModelForQueue(dispatcherMessage, outputRequestModel);
                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", Consts.CmsMethod)
                };
                dispatcherMessage.ContentType =Consts.ContentType;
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
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                if (responseModel == null)
                    throw new MediatorException("IssueVirtualCardIsNull", 0);

                if (responseModel.ServiceRsCode == 1)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("CMS", responseModel.ServiceRsCode.ToSafeString());
                    message.FaMessage = string.IsNullOrEmpty(responseModel.Message) ? message.FaMessage : responseModel.Message;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                   
                }
                dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
