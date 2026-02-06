using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.SmartTurn.GetCenterInfo.Models;
using Mediator.Ex.SmartTurn.GetCenterInfo.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.SmartTurn.GetCenterInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.SmartTurn.GetCenterInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var smartTurnToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(smartTurnToken))
                    throw new MediatorException("SmartTurnTokenIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.Authorization, smartTurnToken },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, headers);

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.ContentType = MediatorConst.TextContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var rsCode = response.Success.GetValueOrDefault() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.InvalidServerResponse;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                Result result;

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (rsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        if (!string.IsNullOrWhiteSpace(response.Message))
                            message.FaMessage = response.Message;
                    }
                    else if (response.Data is null)
                        throw new MediatorException("ResponseDataIsNull", (int)RsCodeType.InvalidServerResponse);

                    result = Result.Create(message, response);
                }
                else
                {
                    List<ErrorItem> errors = null;

                    if (response.Success != null && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                    else if (response.Errors?.Id != null && response.Errors.Id.Any())
                        errors = await GenerateErrorList(requestManager);

                    result = Result.Create(message, errors);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS       

        private async Task<List<ErrorItem>> GenerateErrorList(IRequestManager requestManager)
        {

            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidData);
            var errorResponseList = new List<ErrorItem>()
            {
                new ErrorItem
                {
                    Code = message.RsCode,
                    Desc = message.FaMessage,
                    ParamName = nameof(InputRequest.CenterId),
                    ParamPath = nameof(InputRequest.CenterId),
                }
            };
            return errorResponseList;
        }

        #endregion
    }
}
