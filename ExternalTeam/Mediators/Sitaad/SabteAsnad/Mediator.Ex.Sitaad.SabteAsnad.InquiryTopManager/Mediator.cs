using Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Helpers;
using Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Shared;
using Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;

//ESBEX-3390
namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                CalculateHeader(dispatcherMessage, apiKey, pid);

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
                    throw new MediatorException("SitaadResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    var data = response.Result.Data;

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {

                        if (data is null)
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                        else
                        {
                            if (data.Result != null && !string.IsNullOrWhiteSpace(data.Result.Code))
                            {
                                result = IsSuccessResult(dispatcherMessage, data.Result.Code) ?
                                         Result.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data.Result.Message, data.Result.No, data.TheCCompany) :
                                         Result.CreateUnSuccess(await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.Result.Code), response: data.TheCCompany, data.Result.No);
                            }
                            else
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.Result?.Code);

                                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(data.Result?.Message))
                                    message.FaMessage = data.Result.Message;

                                result = Result.CreateUnSuccess(message, response: data.TheCCompany, data.Result.No);
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.CreateUnSuccess(message, number: data?.Result?.No);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.CreateUnSuccess(message);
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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apiKey, string pid)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey,apiKey },
                { MediatorConst.PackageId,pid},
                { MediatorConst.ContentType,MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, string rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessResultCodes).SplitString(",").ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }

        #endregion
    }
}
