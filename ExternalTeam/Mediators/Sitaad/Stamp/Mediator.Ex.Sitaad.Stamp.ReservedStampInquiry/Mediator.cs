using Mediator.Ex.Sitaad.Stamp.ReservedStampInquiry.Models.SubModels;
using Mediator.Ex.Sitaad.Stamp.ReservedStampInquiry.Helpers;
using Mediator.Ex.Sitaad.Stamp.ReservedStampInquiry.Models;
using Mediator.Ex.Sitaad.Stamp.ReservedStampInquiry.Shared;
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
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Linq;
using System;

//ESBEX-3427
namespace Mediator.Ex.Sitaad.Stamp.ReservedStampInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var apiKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var packageIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                var tokenInfo = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenInfoValue);
                var accessId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.AccessId);

                var outputRequest = OutputRequest.Create(inputRequest, accessId);

                CalculateHeader(dispatcherMessage, apiKeyValue, packageIdValue, tokenInfo);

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

                if (response.Result?.Status is null)
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                else
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessStatusCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    var data = response.Result.Data;

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                        else
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            result = Result.Create(message, data);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                        result = Result.Create(message);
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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apiKey, string pid, string tokenInfo)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey,apiKey },
                { MediatorConst.PackageId,pid},
                { MediatorConst.TokenInfo,tokenInfo},
                { MediatorConst.ContentType,MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}
