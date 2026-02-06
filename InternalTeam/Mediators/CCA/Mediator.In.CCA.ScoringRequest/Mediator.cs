using Mediator.In.CCA.ScoringRequest.Common;
using Mediator.In.CCA.ScoringRequest.Models;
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
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.CCA.ScoringRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Helper.ValidateParameter(inputRequestModel.CalculateParameters, inputRequestModel.SearchParameters);
                Helper.AddToHeader(dispatcherMessage, inputRequestModel);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateRequest(inputRequestModel).ToSafeJson().ConvertToBytes();

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK || dispatcherMessage.StatusCode == HttpStatusCode.Created)
                {
                    // success 
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.NoContent)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.PreconditionFailed)
                {
                    var message = await requestManager.GetResultMessageByRsCode(5166);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var message = await requestManager.GetResultMessageByRsCode(2949);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(3209);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);

                    //3209
                    // failed
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK;


            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}