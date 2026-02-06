using Mediator.In.CCA.ScoringByApiServices.Helpers;
using Mediator.In.CCA.ScoringByApiServices.Models;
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
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.CCA.ScoringByApiServices
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                CommonHelper.ValidateInputRequest(inputRequestModel);

                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateRequest(inputRequestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                CommonHelper.AddToHeader(dispatcherMessage, inputRequestModel);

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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message = new Message();
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK || dispatcherMessage.StatusCode == HttpStatusCode.Created)
                    message = await requestManager.GetResultMessageByRsCode(1);
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.NoContent)
                {
                    message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.PreconditionFailed)
                {
                    message = await requestManager.GetResultMessageByRsCode(5166);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    message = await requestManager.GetResultMessageByRsCode(2949);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(3209);

                }

                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
