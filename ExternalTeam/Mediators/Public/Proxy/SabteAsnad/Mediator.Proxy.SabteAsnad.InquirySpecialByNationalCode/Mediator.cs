using Mediator.Proxy.SabteAsnad.InquirySpecialByNationalCode.Models;
using Mediator.Proxy.SabteAsnad.InquirySpecialByNationalCode.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Net;

//ESBEX-2880, ESBEX-3519
namespace Mediator.Proxy.SabteAsnad.InquirySpecialByNationalCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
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
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ProxyResponseIsEmpty", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                    if (response is null)
                        throw new MediatorException("ProxyResponseIsNull", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);

                    bool changeState = false;

                    var apiKeyListForChangeResult = dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.ApiKeyListForChangeResult, out var apikeys) && !string.IsNullOrWhiteSpace(apikeys) ? apikeys.SplitString(",") : null;

                    if (apiKeyListForChangeResult != null && apiKeyListForChangeResult.Contains(dispatcherMessage.ApiKey))
                        changeState = true;

                    if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        if (response.ResultData != null)
                        {

                            dispatcherMessage.EndPointResponse = EsbResultData.Create(response.ResultData, changeState).ToSafeJson();
                        }
                        else
                        {
                            response.RsCode = (int)RsCodeType.UnknownError;
                            var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                            response.Message = message.FaMessage;
                            dispatcherMessage.EndPointResponse = response.ToSafeJson();
                        }
                    }
                    else if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                        dispatcherMessage.EndPointResponse = response.ResultData != null ? EsbResultData.Create(response.ResultData, changeState).ToSafeJson() : new InquirySpecialByNationalCodeResult().ToSafeJson();
                    else
                        dispatcherMessage.EndPointResponse = response.ToSafeJson();
                }
                else if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.NixAddress, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ProxyResponseIsEmpty", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NixResponse>() ?? throw new MediatorException("ProxyResponseIsNull", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);
                    if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        if (response.ResultData != null)
                            dispatcherMessage.EndPointResponse = EsbResultData.Create(response.ResultData).ToSafeJson();
                        else
                        {
                            response.RsCode = (int)RsCodeType.UnknownError;
                            var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                            response.Message = message.FaMessage;
                            dispatcherMessage.EndPointResponse = response.ToSafeJson();
                        }
                    }
                    else if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                        dispatcherMessage.EndPointResponse = response.ResultData != null ? EsbResultData.Create(response.ResultData).ToSafeJson() : new EsbResultData().ToSafeJson();
                    else
                        dispatcherMessage.EndPointResponse = response.ToSafeJson();
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<InquirySpecialByNationalCodeResult>();
                    dispatcherMessage.EndPointResponse = response != null ? EsbResultData.Create(response).ToSafeJson() : new InquirySpecialByNationalCodeResult().ToSafeJson();
                }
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
    }
}