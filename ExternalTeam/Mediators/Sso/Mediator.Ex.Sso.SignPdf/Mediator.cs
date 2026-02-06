using Microsoft.Extensions.Logging;
using Mediator.Ex.Sso.SignPdf.Shared;
using Mediator.Ex.Sso.SignPdf.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Sso.SignPdf
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>()) ?? throw new MediatorException("SsoSignPdfResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = response.RsCode == (int)BankSignRsCodeType.SUCCESSFUL_SIGN
                   ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                   : await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response?.RsCode.ToSafeString());

                if (!string.IsNullOrWhiteSpace(response?.ErrorMessage?.Message))
                    message.FaMessage = response?.ErrorMessage?.Message;

                if (message.RsCode == (int)RsCodeType.SuccessResult)
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BankSignMediatorName}", BankSignResult.Create(response.SignedData).ToSafeJson());

                var result = Result.Create(message, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);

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

