using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models;
using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Shared;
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

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit
{
    /// <summary>
    /// ESBDGT-512
    /// سرویس ارائه مشخصات پرونده فعال گشایش شده برای مشتری
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions[Settings.Username],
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
                dynamic deserializeResponse = null;
                CoreMessage coreMessage = null;
                Response response = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
                .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                if (deserializeResponse is Response)
                {
                    response = deserializeResponse;
                    coreMessage = CoreMessage.Create(response?.IlcActiveCustomerCreditVO?.RsCode, response?.IlcActiveCustomerCreditVO?.ErrorMessage);
                }
                else
                {
                    var generalVO = deserializeResponse as GeneralVO;
                    coreMessage = CoreMessage.Create(generalVO.rsCode, generalVO.errorMessage);
                }

                var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSourceName, coreMessage.RsCode.ToSafeString());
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