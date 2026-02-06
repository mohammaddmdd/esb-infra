using Mediator.Dgt.PodDgt.VirtualBillReceipt.Helpers;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models.ResponseModels;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodDgt.VirtualBillReceipt
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.UrlEncodeParams = OutputRequest.Set(inputRequest,
                dispatcherMessage.StaticValues[ConstVariables.ValueScProductId],
                dispatcherMessage.ApiOptions[ConstVariables.ValueScApiKey]);
                var header = new Dictionary<string, string>
                {
                    { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken]},
                    { ConstVariables.KeyTokenIssuer, dispatcherMessage.StaticValues[ConstVariables.ValueTokenIssuer] },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, header);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.FormUrlEncodced;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                VirtualBillReceiptViewModel virtualBillReceipt = new VirtualBillReceiptViewModel();
                if (response == null)
                    throw new MediatorException("PodVirtualBillReceiptIsNull", (int)RsCodeType.UnknownError);

                if (string.IsNullOrWhiteSpace(response.Result?.Result))
                {
                    virtualBillReceipt = await SetResultOnInValidResponse(requestManager, response);
                    virtualBillReceipt.Response = response;
                }
                else
                    virtualBillReceipt = await SetResultOnValidVirtualBillReceiptResponse(dispatcherMessage, requestManager, response, logger);

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.EndPointResponse = Result.Create(virtualBillReceipt.Message, virtualBillReceipt.Response).ToSafeJson();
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

        private async Task<VirtualBillReceiptViewModel> SetResultOnValidVirtualBillReceiptResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response, ILogger logger)
        {
            ResponseInnerResult virtualBillReceipt = null;
            Message message = null;
            try
            {
                virtualBillReceipt = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"PodVirtualBillReceiptIsNotDeserializeable:{ex.Message}");
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
            }
            bool innerDataIsSuccessfull = (!string.IsNullOrWhiteSpace(virtualBillReceipt?.InsertVirtualVosoliResult?.ResponseType) && virtualBillReceipt?.InsertVirtualVosoliResult?.ResponseType.ToSafeLong() == 0);

            if (!response.HasError.GetValueOrDefault(true) && innerDataIsSuccessfull)//success --> set correct message
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
            else
            {//response is false
                if (!response.HasError.GetValueOrDefault(true) && !(innerDataIsSuccessfull))
                {//pod response is true ,thirdparty is false
                    if (string.IsNullOrWhiteSpace(virtualBillReceipt?.InsertVirtualVosoliResult?.ResponseType))//pod response is true ,thirdparty is false and no result to map message
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    else
                    {//pod response is true ,thirdparty is false-->there is a result to set correct message
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.SourcePodTelekish, virtualBillReceipt?.InsertVirtualVosoliResult?.ResponseType);
                        if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(virtualBillReceipt?.InsertVirtualVosoliResult?.ResponseDesc))
                            message.FaMessage = virtualBillReceipt?.InsertVirtualVosoliResult?.ResponseDesc;
                    }
                }
                else
                {//pod response is false , no thirdparty response --> set correct message
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.SourcePodIpg, response.ErrorCode);
                    if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                }
            }
            VirtualBillReceiptViewModel endpointResult = new VirtualBillReceiptViewModel() { Message = message, Response = response };
            return endpointResult;
        }

        private async Task<VirtualBillReceiptViewModel> SetResultOnInValidResponse(IRequestManager requestManager, Response response)
        {
            Message message = response.HasError.GetValueOrDefault(true)
                ? await requestManager.GetThirdPartyResultMessages(ConstVariables.SourcePodIpg, response.ErrorCode.ToSafeString())
                : await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
            return VirtualBillReceiptViewModel.Create(message, response.ErrorCode.ToSafeString(), response.Message);
        }
    }
}
