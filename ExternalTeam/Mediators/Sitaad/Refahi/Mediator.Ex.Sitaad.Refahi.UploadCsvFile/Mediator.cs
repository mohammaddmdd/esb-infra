using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models;
using Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using System.Text;

namespace Mediator.Ex.Sitaad.Refahi.UploadCsvFile
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenValue);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SitaadRefahiTokenIsEmpty", (int)RsCodeType.UnknownError);

                var multipartContents = dispatcherMessage.GetExtraValue<Dictionary<string, MultipartContent>>(MediatorConst.MultipartContent);

                if (multipartContents is null || !multipartContents.Any())
                    throw new MediatorException("ExtraMultipartContentsNull", (int)RsCodeType.WrongInputParameters);

                var apiKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var packageIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                CalculateHeader(dispatcherMessage, apiKeyValue, packageIdValue, token);

                var sb = new StringBuilder();
                foreach (var item in multipartContents.Where(w => w.Value.PropType == MultipartPropType.Text))
                    sb.AppendLine($"key:{item.Key} - val:{item.Value.ContentString}");
                logger.MediatorInFlowData(sb.Length != 0 ? sb.ToString() : "Input Empty");

                var inputRequest = InputRequest.Set(multipartContents);
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.MultipartContents = outputRequest;
                dispatcherMessage.ContentType = MediatorConst.MultipartContentType;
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
                    throw new MediatorException("SitaadResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);
                Result result;
                Message message;

                BaseResponse response = null;
                Policy<BaseResponse>
                   .Handle<Exception>()
                   .Fallback((cancellationToken) => response = JsonConvert.DeserializeObject<StringDataResponse>(dispatcherMessage.EndPointResponse))
                   .Execute(() => response = JsonConvert.DeserializeObject<ObjectiveDataResponse>(dispatcherMessage.EndPointResponse));

                switch (response)
                {
                    case ObjectiveDataResponse objRes:
                        {
                            if (objRes.Result.Status != null)
                            {
                                var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                                var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                                if (successCodes.Contains(objRes.Result.Status.StatusCode.ToSafeString()))
                                {
                                    var data = objRes.Result.Data;
                                    if (data is null)
                                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                                    else
                                    {
                                        if (data.Success)
                                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data);
                                        else
                                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                                    }
                                }
                                else
                                {
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, objRes.Result.Status.StatusCode.ToSafeString());

                                    //if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(objRes.Result.Status.Message))
                                    //    message.FaMessage = objRes.Result.Status.Message;

                                    result = Result.Create(message);
                                }
                            }
                            else
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));

                            break;
                        }
                    case StringDataResponse stringRes:
                        {                            
                            if (stringRes.Result?.Status != null)
                            {
                                var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                                var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                                if (successCodes.Contains(stringRes.Result.Status.StatusCode.ToSafeString()))
                                {
                                    var data = stringRes.Result.Data;
                                    if (string.IsNullOrWhiteSpace(data))
                                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                                    else
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, stringRes.Result.Status.StatusCode?.ToSafeString());                                        
                                        result = Result.Create(message);
                                    }
                                }
                                else
                                {
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, stringRes.Result.Status.StatusCode.ToSafeString());

                                    //if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(stringRes.Result.Status.Message))
                                    //    message.FaMessage = stringRes.Result.Status.Message;

                                    result = Result.Create(message);
                                }
                            }
                            else
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));

                            break;
                        }
                    default:
                        {
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                            break;
                        }
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.ContentType;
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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apiKey, string pid, string token)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey, apiKey },
                { MediatorConst.PackageId, pid },
                { MediatorConst.Authorization, token },
                { MediatorConst.ContentType, MediatorConst.MultipartContent }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}
