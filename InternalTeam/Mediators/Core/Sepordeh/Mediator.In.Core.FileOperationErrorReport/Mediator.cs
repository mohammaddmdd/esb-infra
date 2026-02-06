using Mediator.In.Core.FileOperationErrorReport.Models;
using Mediator.In.Core.FileOperationErrorReport.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.FileOperationErrorReport
{
    /// <summary>
    ///گزارش خطاهای فایل انتقال وجه گروهی سمات 
    /// ESBDGT-227
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[Settings.Username],
                                                                                                     dispatcherMessage.ApiOptions[Settings.Password],
                                                                                                     dispatcherMessage.ApiOptions[Settings.IP],
                                                                                                     dispatcherMessage.ApiOptions[Settings.CurrentBranch]);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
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
                dynamic deserializedResponse = null;
                CoreMessage coreMessage = null;
                Response response = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
                .ExecuteAsync(async () => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                if (deserializedResponse is Response)
                {
                    response = deserializedResponse;
                    coreMessage = CoreMessage.Create(response.RsCode, response.ErrorMessage);
                }
                else
                {
                    var generalVO = deserializedResponse as GeneralVO;
                    coreMessage = CoreMessage.Create(generalVO.rsCode, generalVO.errorMessage);
                }

                var message = coreMessage.RsCode == CoreRsCodes.Success ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                    await requestManager.GetThirdPartyResultMessages("Core", coreMessage.RsCode.ToSafeString());

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                {
                    message.FaMessage = string.IsNullOrEmpty(coreMessage?.ErrorMessage) ? message.FaMessage : coreMessage.ErrorMessage;
                    response = null;
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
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
