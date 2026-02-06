using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.SmartTurn.AddBooking.Models;
using Mediator.Ex.SmartTurn.AddBooking.Shares;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.SmartTurn.AddBooking.Helpers.HeaderHelper;

namespace Mediator.Ex.SmartTurn.AddBooking
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SmartTurnTokenIsNull", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var headersDictionary = new Dictionary<string, string>()
                {
                    { MediatorConst.AuthorizationHeader, token }
                };
                HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.TextContentType;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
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
                    throw new MediatorException("SmartTurnResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response is null)
                    throw new MediatorException("SmartTurnResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                var rscode = (int)(response.Success.GetValueOrDefault() ? RsCodeType.SuccessResult : RsCodeType.InvalidServerResponse);
                var message = await requestManager.GetResultMessageByRsCode(rscode);
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (rscode == (int)RsCodeType.InvalidServerResponse)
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
        #region
        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
               $"{nameof(InputRequest.CenterId)}",
               $"{nameof(InputRequest.Mobile)}",
               $"{nameof(InputRequest.DateId)}"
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
