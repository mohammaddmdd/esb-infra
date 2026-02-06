using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Walex.Rollback.Models;
using Mediator.Ex.Walex.Rollback.Shared;
using Mediator.Ex.Walex.Rollback.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2758
namespace Mediator.Ex.Walex.Rollback
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaders(dispatcherMessage);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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
                Result result;
                var rsCode = dispatcherMessage.StatusCode == HttpStatusCode.OK ? (int)RsCodeType.SuccessResult : (int)RsCodeType.InvalidServerResponse;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                    result = Result.Create(message);
                else if (dispatcherMessage.StatusCode == HttpStatusCode.AlreadyReported)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RequestHasAlreadyBeenSuccessfullyAccepted);
                    result = Result.Create(message);
                }
                else
                {
                    List<ErrorItem> errorList = null;

                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("WalexResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response is null)
                        throw new MediatorException("WalexResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    if (response.ErrorType.Equals(ErrorType.Validation, StringComparison.OrdinalIgnoreCase))
                        errorList = GenerateErrorList(response);
                    else if (response.ErrorType.Equals(ErrorType.NotFound, StringComparison.OrdinalIgnoreCase))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OcpCustomerHasNoCredit);
                    else if (response.ErrorType.Equals(ErrorType.Forbidden, StringComparison.OrdinalIgnoreCase))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.Forbidden);
                    else if (response.ErrorType.Equals(ErrorType.Unauthorized, StringComparison.OrdinalIgnoreCase))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.TheUserIsNotAuthenticated);

                    result = Result.Create(message, errorList);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.XApiKey, dispatcherMessage.ApiOptions[MediatorConst.XApiKeyValue]},
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static List<ErrorItem> GenerateErrorList(Response response)
        {
            if (response?.Metadata is null) return null;

            var errorResponseList = new List<ErrorItem>();
            var messages = response.Metadata.SelectTokens("$.." + MediatorConst.MessageProperty);

            foreach (var message in messages)
            {
                if (!string.IsNullOrWhiteSpace(message.ToSafeString()))
                {
                    var errorItem = new ErrorItem
                    {
                        Desc = message.ToSafeString(),
                        Code = (int)RsCodeType.WrongInputParameters

                    };
                    errorResponseList.Add(errorItem);
                }
            }

            return errorResponseList;
        }

        #endregion
    }
}