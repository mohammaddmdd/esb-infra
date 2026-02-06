using Mediator.Proxy.SabteAsnad.InquirySpecialByName.Models.SubModels;
using Mediator.Proxy.SabteAsnad.InquirySpecialByName.Shared;
using Mediator.Proxy.SabteAsnad.InquirySpecialByName.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Net;
using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

//ESBEX-3350 , 3351
namespace Mediator.Proxy.SabteAsnad.InquirySpecialByName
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
                var uri = dispatcherMessage.EndPointModel.EndPointUri;

                #region Sitaad

                if (uri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ProxyResponseIsEmpty", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);


                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SitaadResponse>() ?? throw new MediatorException("ProxyResponseIsNull", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);


                    if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        if (response.ResultData != null)
                            dispatcherMessage.EndPointResponse = response.ResultData.ToSafeJson();
                        else
                        {
                            response.RsCode = (int)RsCodeType.UnknownError;
                            var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                            response.Message = message.FaMessage;
                            dispatcherMessage.EndPointResponse = response.ToSafeJson();
                        }
                    }
                    else if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                        dispatcherMessage.EndPointResponse = response.ResultData != null ? response.ResultData.ToSafeJson() : new ResultData().ToSafeJson();
                    else
                        dispatcherMessage.EndPointResponse = response.ToSafeJson();
                }

                #endregion

                #region Nix

                if (uri.Contains(MediatorConst.NixAddress, StringComparison.OrdinalIgnoreCase))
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

                #endregion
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