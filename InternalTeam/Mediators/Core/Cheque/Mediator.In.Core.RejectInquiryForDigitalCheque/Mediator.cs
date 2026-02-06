using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.Core.RejectInquiryForDigitalCheque.Models;
using Mediator.In.Core.RejectInquiryForDigitalCheque.Shared;
using Mediator.In.Core.RejectInquiryForDigitalCheque.Models.SSO;
using Mediator.In.Core.RejectInquiryForDigitalCheque.Helpers;

namespace Mediator.In.Core.RejectInquiryForDigitalCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Validator.RemoveExtraHeaders(dispatcherMessage);
                string requestCode = dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE");

                if (string.IsNullOrEmpty(requestCode))
                {

                    requestCode = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>().RequestCode;
                }
                else
                {
                    requestCode = requestCode.JsonDeserialize<InputRequestModelSSO>().RequestId;
                }
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(
                                                                    requestCode,
                                                                    dispatcherMessage.ApiOptions[Consts.CoreUsername],
                                                                    dispatcherMessage.ApiOptions[Consts.CorePassword],
                                                                    dispatcherMessage.ApiOptions[Consts.CoreIP],
                                                                    dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch]
                                                                    );

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.UrlEncodedContentType;
            }
            catch (MediatorException exception)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message,0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();

                var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, reponse?.rsCode);
                if (message.RsCode == (int)RsCodeType.SuccessResult)
                {
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                }
                else
                {
                    message.FaMessage = string.IsNullOrEmpty(reponse?.errorMessage) ? message.FaMessage : reponse?.errorMessage;
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                }
                dispatcherMessage.ContentType = Consts.ContentTypeJson;
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message,0);
            }
        }
    }
}