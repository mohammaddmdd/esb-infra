using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Nix.Transport.LicenceInquiry.Helpers;
using Mediator.Ex.Nix.Transport.LicenceInquiry.Models;
using Mediator.Ex.Nix.Transport.LicenceInquiry.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using Polly;

//ESBEX-3250
namespace Mediator.Ex.Nix.Transport.LicenceInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.NixTransportToken);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("NixTransportTokenIsNull", (int)RsCodeType.UnknownError);

                var tokenV3 = dispatcherMessage.GetExtraValue<string>(MediatorConst.NixTransportTokenV3);
                if (string.IsNullOrWhiteSpace(tokenV3))
                    throw new MediatorException("NixTransportTokenV3IsNull", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.SendBodyInGetRequest = true;

                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PidValue);
                CalculateHeaders(dispatcherMessage, token, tokenV3, pid);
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
                    throw new MediatorException("TransportLicenceInqResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);
                
                Response nixResponse = null;
                Policy<Response>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => nixResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>())
                    .Execute(() => nixResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());

                Result result;
                Message message;

                var requestId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.RequestId, out var headerRequestId))
                    requestId = headerRequestId.FirstOrDefault();

                if (nixResponse is SuccessResponse response)
                {
                    if (response.Result?.Status != null)
                    {
                        var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                        var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                        if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                        {
                            if (response.Result.Data is null)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                result = Result.CreateUnSuccess(message, requestId);
                            }
                            else if (response.Result.Data.Data != null)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, response, requestId);
                            }
                            else if (response.Result.Data.ServiceStatus.AnyNotNull())
                            {
                                var serviceStatus = response.Result.Data.ServiceStatus.FirstOrDefault();
                                var code = !string.IsNullOrWhiteSpace(serviceStatus.Message) ? serviceStatus.Message : serviceStatus.Status?.FirstOrDefault();
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, code);
                                
                                if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    result = Result.CreateSuccess(message, response, requestId);
                                }
                                else
                                    result = Result.CreateUnSuccess(message, requestId);
                            }
                            else
                            {
                                //message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                                //if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                                //    message.FaMessage = response.Result.Status.Message;
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                                    message.FaMessage = response.Result.Status.Message;

                                result = Result.CreateUnSuccess(message, requestId);
                            }
                        }
                        else
                        {
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                            //if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            //    message.FaMessage = response.Result.Status.Message;
                            result = Result.CreateUnSuccess(message, requestId);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                        result = Result.CreateUnSuccess(message, requestId);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.CreateUnSuccess(message, requestId);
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

        #region Private Mehtod        

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token, string tokenV3, string pid)
        {
            var headers = new Dictionary<string, string>()
            {
                { MediatorConst.PidKey , pid },
                { MediatorConst.Authorization, token},
                { MediatorConst.XAuthorization, tokenV3},
                { MediatorConst.ContentType, MediatorConst.JsonContentType},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        #endregion
    }
}
