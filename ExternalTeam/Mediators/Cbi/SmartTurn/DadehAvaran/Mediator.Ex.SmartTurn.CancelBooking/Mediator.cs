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
using Mediator.Ex.SmartTurn.CancelBooking.Models;
using Mediator.Ex.SmartTurn.CancelBooking.Shares;
using Mediator.Ex.SmartTurn.CancelBooking.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.SmartTurn.CancelBooking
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
                dispatcherMessage.ContentType = MediatorConst.TextPlain;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

                var rsCode = response.Success.GetValueOrDefault(false) ? (int)RsCodeType.SuccessResult : (int)RsCodeType.InvalidServerResponse;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                Result result;
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (rsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;

                    result = Result.Create(message);
                }
                else
                {
                    List<ErrorItem> errors = null;

                    if (response.Success != null && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                    else if (response.Errors != null)
                    {
                        var insideMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidData);
                        errors = GenerateErrorList(response, insideMessage);
                    }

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
                $"{nameof(InputRequest.QueueDate)}",
                $"{nameof(InputRequest.CenterId)}",
                $"{nameof(InputRequest.Mobile)}",
                $"{nameof(InputRequest.QCode)}"
            };
        }

        private List<ErrorItem> GenerateErrorList(Response response, Message message)
        {
            var errors = JObject.Parse(response.Errors.ToSafeString());
            var objProps = errors.Properties().Select(p => p.Name.ToLower()).ToArray();

            if (objProps == null || !objProps.Any()) return null;

            List<ErrorItem> errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in objProps)
            {
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error, StringComparison.OrdinalIgnoreCase) >= 0);

                if (propPath != null)
                {
                    var errorItem = new ErrorItem
                    {
                        ParamName = propPath,
                        ParamPath = propPath,
                        Desc = message.FaMessage,
                        Code = message.RsCode
                    };

                    errorResponseList.Add(errorItem);
                }
            }

            return !errorResponseList.Any() ? null : errorResponseList;
        }

        #endregion
    }
}
