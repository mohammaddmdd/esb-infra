using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.PodIpg.SendOtp.Shared;
using Mediator.Ex.PodIpg.SendOtp.Models;
using Mediator.Ex.PodIpg.SendOtp.Helpers;
using Mediator.Ex.PodIpg.SendOtp.Models.Results;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.PodIpg.SendOtp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();               

                var podIpgHeadersValue = dispatcherMessage.ApiOptions[SendOtpConst.PodIpgHeaders];
                var PodIpgSignatureValue = dispatcherMessage.ApiOptions[SendOtpConst.PodIpgSignature];
                var headerValue =
                    $"Signature {SendOtpConst.KeyId}={inputRequest.KeyId},{SendOtpConst.Signature}={PodIpgSignatureValue},{SendOtpConst.HeadersValue}={podIpgHeadersValue}";
                var headers = new Dictionary<string, string> { { SendOtpConst.Authorization, headerValue } };
                HeadersHelper.AddHeaders(dispatcherMessage, headers);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = SendOtpConst.UrlEncodeContentType;
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
                dispatcherMessage.EndPointModel.EndPointUri = $"{dispatcherMessage.GetEndPoint()}/{inputRequest.CellphoneNumber}";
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
                if (response == null)
                    throw new MediatorException("ResponseNull", (int)RsCodeType.OperationFailedProblem);

                var message = dispatcherMessage.IsSuccessStatusCode
                   ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                   : await requestManager.GetThirdPartyResultMessages(SendOtpConst.SourceName, response.Error);

                if (message.RsCode == 0 && !string.IsNullOrEmpty(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(message, message.RsCode == (int)RsCodeType.SuccessResult ? response : null).ToSafeJson();
                dispatcherMessage.ContentType = SendOtpConst.JsonContentType;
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
