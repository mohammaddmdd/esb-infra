using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.SmartTurn.GetCenterService.Models;
using Mediator.Ex.SmartTurn.GetCenterService.Shares;
using Mediator.Ex.SmartTurn.GetCenterService.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.SmartTurn.GetCenterService
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var smartTurnToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(smartTurnToken))
                    throw new MediatorException("SmartTurnTokenIsNull", (int)RsCodeType.UnknownError);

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
                    else if (response.Data is null || !response.Data.Any())
                        throw new MediatorException("ResponseDataIsNull", (int)RsCodeType.InvalidServerResponse);

                    result = Result.Create(message, response);
                }
                else
                {
                    List<ErrorItem> errors = null;

                    if (response.Success != null && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                    else if (response.Errors != null)
                        errors = await GenerateErrorList(requestManager, response);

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

        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
               $"{nameof(InputRequest.CenterId)}",
               $"{nameof(InputRequest.PageIndex)}",
               $"{nameof(InputRequest.PageSize)}"
            };
        }

        private async Task<List<ErrorItem>> GenerateErrorList(IRequestManager requestManager, Response response)
        {
            var errors = response.Errors.ToSafeJson().ToSafeJObject();
            var objProps = errors.Properties().Select(p => p.Name.ToLower()).ToArray();

            if (objProps is null || !objProps.Any())
                return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidData);
            foreach (var error in objProps)
            {
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error, StringComparison.OrdinalIgnoreCase) >= 0);

                if (propPath != null)

                    errorResponseList.Add(new ErrorItem
                    {
                        ParamName = propPath,
                        ParamPath = propPath,
                        Desc = message.FaMessage,
                        Code = message.RsCode
                    });
            }

            return errorResponseList;
        }

        #endregion
    }
}
