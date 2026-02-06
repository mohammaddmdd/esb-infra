using Mediator.DeterminePodStatus.CommonHelpers;
using Mediator.DeterminePodStatus.Models;
using Mediator.DeterminePodStatus.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.DeterminePodStatus
{
    /// <summary>
    /// ESBDGT-574
    /// سرویس تعیین وضعیت تراکنش پاد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestString = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var inputRequest = requestString.JsonDeserialize<InputRequest>();

                if (CommonHelper.IsBadRequest(inputRequest))
                    throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", (int)RsCodeTypes.WrongInputParameters);


                (bool isSuccess, int rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                    throw new MediatorException("InvalidTrxFormat", rsCode);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[Settings.Username],
                                                                                                     dispatcherMessage.ApiOptions[Settings.Password],
                                                                                                     dispatcherMessage.ApiOptions[Settings.IP],
                                                                                                     dispatcherMessage.ApiOptions[Settings.CurrentBranch]);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                   .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ICTPodReturnVO>());

                switch (deserializedResult)
                {
                    case ICTPodReturnVO responseModel:
                        var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, responseModel.rsCode);
                        switch (message.RsCode)
                        {
                            case 1:
                                dispatcherMessage.EndPointResponse = Result.SetSuccessResult(message, responseModel);
                                break;
                            default:
                                message.FaMessage = responseModel.errorMessage != null ? responseModel.errorMessage : message.FaMessage;
                                dispatcherMessage.EndPointResponse = Result.SetUnsuccessResult(message, responseModel.responseDateTime);
                                break;
                        }
                        break;
                    case GeneralVO generalResult:
                        var generalMessage = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, deserializedResult?.rsCode);
                        generalMessage.FaMessage = !string.IsNullOrEmpty(deserializedResult.errorMessage) ? deserializedResult.errorMessage : generalMessage.FaMessage;
                        dispatcherMessage.EndPointResponse = Result.SetUnsuccessResult(generalMessage, deserializedResult.responseDateTime);
                        break;
                }
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", (int)RsCodeTypes.UnknownError);
            }
        }
    }

}
