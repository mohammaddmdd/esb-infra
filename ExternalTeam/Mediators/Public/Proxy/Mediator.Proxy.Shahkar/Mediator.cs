using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Proxy.Shahkar.Helpers;
using Mediator.Proxy.Shahkar.Models;
using Mediator.Proxy.Shahkar.Shared;
using Microsoft.Extensions.Logging;
using System.Net;

//ESBEX-2851, 3238, 3380
namespace Mediator.Proxy.Shahkar
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadSource, StringComparison.OrdinalIgnoreCase))
                {
                    var outputRequest = OutputRequest.Create(inputRequest);
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                }

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<EsbResponse>();

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadSource, StringComparison.OrdinalIgnoreCase))
                {
                    var providerCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ProviderCode);
                    GenerateEndpoint(dispatcherMessage, requestManager, response, $"{providerCode}{DateTime.Now:yyyyMMddHHmmssff}{new Random().Next(1000, 9999)}");
                }
                else if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.GsbSource, StringComparison.OrdinalIgnoreCase))
                {
                    var providerCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbProviderCode);
                    GenerateEndpoint(dispatcherMessage, requestManager, response, $"{providerCode}{DateTime.Now:yyyyMMddHHmmssffffff}");
                }
                else if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.TosanPgsbSource, StringComparison.OrdinalIgnoreCase))
                {
                    var providerCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TosanPgsbProviderCode);
                    GenerateEndpoint(dispatcherMessage, requestManager, response, $"{providerCode}{DateTime.Now:yyyyMMddHHmmssffffff}");
                }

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

        #region PrivateMethod

        private static void GenerateEndpoint(DispatcherMessage dispatcherMessage, IRequestManager requestManager, EsbResponse response, string requestId)
        {
            if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
            {
                if (response != null && response.RsCode == (int)RsCodeType.WrongInputParameters)
                    GenerateUnSuccessResult(dispatcherMessage, requestManager, response, requestId);
                else if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.Message, out var message) && !string.IsNullOrWhiteSpace(message) && dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.MessageCode, out var messageCode) && !string.IsNullOrWhiteSpace(messageCode))
                {
                    var result = InternalServerErrorResult.Create(message, messageCode);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
            }
            else if (response != null && response.RsCode != (int)RsCodeType.Success)
                GenerateUnSuccessResult(dispatcherMessage, requestManager, response, requestId);
            else
            {
                dispatcherMessage.EndPointResponse = EsbResult.CreateSuccess(response.ResultData).ToSafeJson();                                
            }
        }

        private static async Task GenerateUnSuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, EsbResponse response, string requestId)
        {
            var unSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UnsuccessCodes);
            if (!string.IsNullOrWhiteSpace(unSuccessCodes))
            {
                var providerRsCodeUnsuccess = unSuccessCodes.SplitString(";").FirstOrDefault(a => a.SplitString(":")[0] == response.RsCode.ToSafeString());
                if (!string.IsNullOrWhiteSpace(providerRsCodeUnsuccess))
                {
                    var providerRsCode = providerRsCodeUnsuccess.SplitString(":");
                    if (!int.TryParse(providerRsCode[1], out var rsCode) || rsCode == 0)
                        rsCode = 500;

                    var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.ShahkarSource, rsCode.ToSafeString());
                    dispatcherMessage.EndPointResponse = EsbResult.CreateUnSuccess(message, rsCode, requestId).ToSafeJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = EsbResult.CreateUnSuccess(response.ResultData).ToSafeJson();
                }
            }
            else
            {
                dispatcherMessage.EndPointResponse = EsbResult.CreateUnSuccess(response.ResultData).ToSafeJson();
            }
        }

        #endregion
    }
}