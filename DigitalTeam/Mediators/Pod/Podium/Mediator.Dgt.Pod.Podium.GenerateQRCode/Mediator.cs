using Mediator.Dgt.Pod.Podium.GenerateQRCode.Helpers;
using Mediator.Dgt.Pod.Podium.GenerateQRCode.Models;
using Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.OutputRequestModels;
using Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GenerateQRCode.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode
{
    /// <summary>
    /// ESBDGT-224
    /// سرویس ایجاد QR کد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                JObject jOutput = (JObject)JsonConvert.DeserializeObject(dispatcherMessage.BodyBytes.ConvertToString());
                jOutput.Remove(nameof(InputRequest.InvoiceId));
                jOutput.Remove(nameof(InputRequest.ExtraContent));

                var outputDataTemp = OutputRequestData.Create(inputRequest);
                foreach (var item in outputDataTemp)
                    jOutput.Add(item.Key, item.Value);

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions[Settings.ApiToken] },
                    { "_token_issuer_", dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeadersHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions[Settings.ScProductId], dispatcherMessage.ApiOptions[Settings.ScApiKey], jOutput.ToSafeJson());

                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("GenerateQRCodeResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message = new Message();
                ResponseInnerResult responseInnerResult = null;
                if (!response.HasError.GetValueOrDefault(true))
                {
                    if (!string.IsNullOrWhiteSpace(response.Result?.Result))
                    {
                        try
                        {
                            responseInnerResult = response.Result?.Result.JsonDeserialize<ResponseInnerResult>();
                        }
                        catch (Exception ex)
                        {
                            logger.LogWarning($"GenerateQRCodeResponseIsNotDeserializeable:{ex.Message}");
                        }
                    }
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, responseInnerResult).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}