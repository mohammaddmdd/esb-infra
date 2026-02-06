using Polly;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Core.GetBankCertInfo.Models;
using Mediator.Ex.Core.GetBankCertInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Core.GetBankCertInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var certId = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(certId))
                    certId = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>().CertId;


                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(
                    certId,
                    dispatcherMessage.ApiOptions[CertConsts.CoreUsername],
                    dispatcherMessage.ApiOptions[CertConsts.CorePassword],
                    dispatcherMessage.ApiOptions[CertConsts.CoreIP],
                    dispatcherMessage.ApiOptions[CertConsts.CoreCurrentBranch]
                    );

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = CertConsts.UrlEncodedContentType;
            }
            catch (MediatorException exception)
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
                GeneralVO deserializedResult = null;

                await Policy<GeneralVO>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>());

                var message = await requestManager.GetThirdPartyResultMessages(CertConsts.SourceName, deserializedResult.rsCode);
                message.FaMessage = string.IsNullOrEmpty(deserializedResult.errorMessage) ? message.FaMessage : deserializedResult.errorMessage;

                dispatcherMessage.EndPointResponse = message.RsCode == (int)RsCodeType.SuccessResult
                        ? SuccessResult.Create(deserializedResult as Response, message).ToJson()
                        : FailedResult.Create(message).ToJson();


                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = CertConsts.ContentTypeJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}