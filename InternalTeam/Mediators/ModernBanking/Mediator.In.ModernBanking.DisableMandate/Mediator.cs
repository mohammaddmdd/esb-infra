using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.ModernBanking.DisableMandate.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.ModernBanking.DisableMandate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                ValidateToken(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = GenerateRequestBody(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
                dispatcherMessage.ContentType = "application/json";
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
                dynamic serializeResult = null;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    await Policy<dynamic>
                         .Handle<InvalidOperationException>()
                         .FallbackAsync(async cancellationToken => serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>())
                         .ExecuteAsync(async () => serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>());
                    if (serializeResult is ResponseModel responseModel)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel);
                    }
                    else
                    {
                        var model = serializeResult as ErrorResponseModel;
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, model.Title, message.RsCode);
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1711);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var errorModel = serializeResult as ErrorResponseModel;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode, null, errorModel);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, response.Title, 0);
                    dispatcherMessage.StatusCode = dispatcherMessage.StatusCode == HttpStatusCode.TooManyRequests ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        #region Private Methods
        private byte[] GenerateRequestBody(RequestModel requestModel)
        {
            return new Dictionary<string, object>
                {
                   {"uniqueNumber",long.Parse(requestModel.UniqueNumber)},
                   {"recordVersion",long.Parse(requestModel.RecordVersion)}
                }.ToJson().ConvertToBytes();
        }
        private void ValidateToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].GetValue(0).ToString() };

        }
        #endregion
    }
}