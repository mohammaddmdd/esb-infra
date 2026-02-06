using Mediator.In.ModernBanking.DeleteAgents.Helpers;
using Mediator.In.ModernBanking.DeleteAgents.Models;
using Mediator.In.ModernBanking.DeleteAgents.Shared;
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

namespace Mediator.In.ModernBanking.DeleteAgents
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Validator.AccessToken(dispatcherMessage);
                var inputRequestString = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequestModel = inputRequestString.JsonDeserialize<InputRequestModel>();
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel);
                if (!string.IsNullOrEmpty(inputRequestModel.NationalCode))
                {
                    if (dispatcherMessage.RequestHeaders.ContainsKey("NATIONAL_ID"))
                        dispatcherMessage.RequestHeaders.Remove("NATIONAL_ID");
                    dispatcherMessage.RequestHeaders.Add("NATIONAL_ID", new string[] { inputRequestModel.NationalCode });
                }
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.contentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                FailedResponseModel failedResponseModel = null;

                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;

                    case HttpStatusCode.BadRequest:
                        failedResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>();
                        message = await requestManager.GetResultMessageByRsCode(1650);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, failedResponseModel);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        break;

                    case HttpStatusCode.Unauthorized:
                        message = await requestManager.GetResultMessageByRsCode(1865);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;

                    default:
                        message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;
                }

                dispatcherMessage.ContentType = Consts.contentType;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}