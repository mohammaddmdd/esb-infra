using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.SmartTurn.GetCenters.Models;
using Mediator.Ex.SmartTurn.GetCenters.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.SmartTurn.GetCenters
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var smartTurnToken = dispatcherMessage.GetExtraValue<string>("SmartTurnToken");
                if (string.IsNullOrWhiteSpace(smartTurnToken))
                    throw new MediatorException("SmartTurnTokenIsNull", 0);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Set(inputRequest);

                var headersDictionary = new Dictionary<string, string>()
                {
                    { "Authorization", smartTurnToken },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SmartTurnResultIsEmpty", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                    throw new MediatorException("ResponseIsNull", 4129);

                var rsCode = response.Success.GetValueOrDefault(false) ? 1 : 4129;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                Result result;

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (rsCode == 4129 && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;

                    result = Result.Set(message, response);
                }
                else
                {
                    List<ErrorItem> errors = null;

                    if (response.Success != null && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                    else if (response.Errors != null)
                    {
                        errors = new List<ErrorItem>();
                        var errorMsg = (await requestManager.GetResultMessageByRsCode(1066)).FaMessage;
                        if (response.Errors.PageIndex != null && response.Errors.PageIndex.Any())
                            errors.Add(new ErrorItem()
                            {
                                Code = 1066,
                                Desc = errorMsg,
                                ParamName = nameof(response.Errors.PageIndex),
                                ParamPath = nameof(response.Errors.PageIndex),
                            });

                        if (response.Errors.PageSize != null && response.Errors.PageSize.Any())
                            errors.Add(new ErrorItem()
                            {
                                Code = 1066,
                                Desc = errorMsg,
                                ParamName = nameof(response.Errors.PageSize),
                                ParamPath = nameof(response.Errors.PageSize),
                            });
                    }                                        

                    result = Result.Set(message, errors);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
