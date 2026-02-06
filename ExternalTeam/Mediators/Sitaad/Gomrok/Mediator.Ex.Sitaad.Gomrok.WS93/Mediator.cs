using Microsoft.Extensions.Logging;
using Mediator.Ex.Sitaad.Gomrok.WS93.Shared;
using Mediator.Ex.Sitaad.Gomrok.WS93.Models;
using Mediator.Ex.Sitaad.Gomrok.WS93.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Sitaad.Gomrok.WS93
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SitaadGomrokToken);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SitaadGomrokTokenIsNull", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);

                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UsernameValue);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PasswordValue);
                CalculateHeader(dispatcherMessage, pid, token, username,password);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                    throw new MediatorException("SitaadGomrokResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadGomrokResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;
                var innerStatus = response.Result?.Status;

                if (innerStatus == null)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Create(message, response);
                }
                else
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.Split(',').Select(x => x.Trim()).ToList() : new List<string> { "200", "201" };
                    if (successCodes.Contains(innerStatus.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), response);
                        else
                        {
                            var innerData = response.Result.Data.InnerData;
                            if ((innerData != null && innerData.Result.GetValueOrDefault(false)) || data.ErrorCode is null || IsSuccessResult(dispatcherMessage, MediatorConst.GomrokSuccessRsCodes, data.ErrorCode))
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.Create(message, response);
                            }
                            else if (data.ErrorCode != null)
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ErrorCode.ToSafeString());
                                result = Result.Create(message, response);

                            }
                            else
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);
                                result = Result.Create(message, response);
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, innerStatus.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(innerStatus.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.Create(message, response);
                    }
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

        #region Private Methods

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string pid, string token, string username, string password)
        {
            var auth = $"Basic {Convert.ToBase64String($"{username}:{password}".ConvertToBytes())}";

            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.PackageIdKey, pid },
                { MediatorConst.Authorization, token},
                { MediatorConst.X_Authorization, auth},
                { MediatorConst.ContentType, MediatorConst.JsonContentType},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, string key, long? rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, key)?.SplitString(",").Select(long.Parse).ToList();
            return successRscodes != null && successRscodes.Exists(x => x.Equals(rscode));
        }

        #endregion
    }
}
