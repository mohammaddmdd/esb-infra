using Mediator.In.ModernBanking.OfflineTransferDownloadDocuments.Helpers;
using Mediator.In.ModernBanking.OfflineTransferDownloadDocuments.Models;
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

namespace Mediator.In.ModernBanking.OfflineTransferDownloadDocuments
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Validator.ValidateToken(dispatcherMessage);
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(inputRequestModel);
                dispatcherMessage.ContentType = "application/octet-stream";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                Message message;
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:
                        message = await requestManager.GetResultMessageByRsCode(1);
                        string fileName = null;
                        if (dispatcherMessage.RequestHeaders.ContainsKey("content-disposition"))
                        {
                            fileName = dispatcherMessage.RequestHeaders["content-disposition"].FirstOrDefault();
                        }
                        var fileContent = dispatcherMessage.EndPointResponse;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, fileName, fileContent);
                        break;

                    case HttpStatusCode.Unauthorized:
                        message = await requestManager.GetResultMessageByRsCode(1865);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        break;

                    case HttpStatusCode.BadRequest:
                        message = await requestManager.GetResultMessageByRsCode(1038);
                        var errorResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, errorResponseModel);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        break;

                    default:
                        message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        break;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}