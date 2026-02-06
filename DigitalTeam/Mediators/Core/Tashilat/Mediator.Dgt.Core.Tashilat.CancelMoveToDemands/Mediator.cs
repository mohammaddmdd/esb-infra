using Mediator.Dgt.Core.Tashilat.CancelMoveToDemands.Models;
using Mediator.Dgt.Core.Tashilat.CancelMoveToDemands.Shared;
using Microsoft.Extensions.Logging;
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

namespace Mediator.Dgt.Core.Tashilat.CancelMoveToDemands
{
    /// <summary>
    /// ESBDGT-360
    /// لغو انتقال به طبقه پرونده‌های تسهیلات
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
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();

                var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, response.rsCode.ToSafeString());
                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    message.FaMessage = string.IsNullOrEmpty(response?.errorMessage) ? message.FaMessage : response.errorMessage;

                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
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
