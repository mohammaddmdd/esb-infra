using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Result = Mediator.Ex.Walex.Confirm.Models.Result;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Walex.Confirm.Helpers;
using Mediator.Ex.Walex.Confirm.Models;
using Mediator.Ex.Walex.Confirm.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net;
using System;

//ESBEX-2757
namespace Mediator.Ex.Walex.Confirm
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeader(dispatcherMessage);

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

                var rsCode = dispatcherMessage.StatusCode == HttpStatusCode.OK ? RsCodeType.SuccessResult : RsCodeType.InvalidServerResponse;
                var message = await requestManager.GetResultMessageByRsCode((int)rsCode);

                if (rsCode == RsCodeType.SuccessResult)
                    result = Result.Set(message);
                else if (dispatcherMessage.StatusCode == HttpStatusCode.AlreadyReported)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RequestHasAlreadyBeenSuccessfullyAccepted);
                    result = Result.Set(message);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("WalexResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("WalexResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    result = await GenerateResultMessage(message, response, requestManager);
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


        #region PrivateMethods
        
        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.ApiKey, dispatcherMessage.ApiOptions[MediatorConst.ApiKeyValue] }
                };
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static async Task<Result> GenerateResultMessage(Message message, Response response, IRequestManager requestManager)
        {
            if (response is null) return null;
            
            List<ErrorItem> error = null;

            if (response.ErrorType.Equals(ErrorType.Validation, StringComparison.OrdinalIgnoreCase))            
                error = GenerateErrorList(response);            
            else if (response.ErrorType.Equals(ErrorType.NotFound, StringComparison.OrdinalIgnoreCase))
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OcpCustomerHasNoCredit);
            else if (response.ErrorType.Equals(ErrorType.Forbidden, StringComparison.OrdinalIgnoreCase))
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.Forbidden);
            else if (response.ErrorType.Equals(ErrorType.Unauthorized, StringComparison.OrdinalIgnoreCase))
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UserIsNotAuthenticated);
            
            var result = Result.Set(message, error);

            return result;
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
