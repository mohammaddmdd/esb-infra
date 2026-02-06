using Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Helpers;
using Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Models;
using Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Shared;
using Microsoft.Extensions.Logging;
using Polly;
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
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Ach.SearchGroupPayaDetailsFromCore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                //var isStartDateNewPayaSystem = dispatcherMessage.ApiOptions.TryGetValue("ESB-In-StartDateNewPayaSystem", out var startDateNewPayaSystem);
                //if (isStartDateNewPayaSystem &&
                //    !string.IsNullOrEmpty(startDateNewPayaSystem) &&
                //    !string.IsNullOrEmpty(inputRequestModel.FromTransactionDate) &&
                //    inputRequestModel.FromTransactionDate.ToDateTime() >= startDateNewPayaSystem.ToDateTime())
                //{
                //    dispatcherMessage.IsPreMediationStep = true;

                //    var searchPayaDetailsRequest = new
                //    {
                //        FromDate = inputRequestModel.FromTransactionDate,
                //        ToDate = inputRequestModel.ToTransactionDate,
                //        AsyncTrackerId = inputRequestModel.AsyncTrackerId
                //    }.ToSafeJson();
                //    dispatcherMessage.SetExtraValue($"Request-Mediator.In.Ach.SearchPayaDetails".ToUpper(), searchPayaDetailsRequest);
                //}
                //else
                //{
                var searchPayaDetailsRequest = new
                {
                    FromDate = inputRequestModel.FromTransactionDate,
                    ToDate = inputRequestModel.ToTransactionDate,
                    AsyncTrackerId = inputRequestModel.AsyncTrackerId
                }.ToSafeJson();
                dispatcherMessage.SetExtraValue($"Request-Mediator.In.Ach.SearchPayaDetails".ToUpper(), searchPayaDetailsRequest);
                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                    var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest) ?
                        dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                        impureInputRequest.JsonDeserialize<InputRequest>();

                    dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest,
                                                                                                    dispatcherMessage.ApiOptions[Settings.CurrentBranch],
                                                                                                    dispatcherMessage.ApiOptions[Settings.Username],
                                                                                                    dispatcherMessage.ApiOptions[Settings.Password],
                                                                                                    dispatcherMessage.ApiOptions[Settings.IP]);
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                //}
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
                dynamic deserializedResponse = null;
                Message message = null;
                Response response = null;
                GeneralVO generalVO = null;
                bool isRecordNotFound = false;
                CoreMessageModel coreMessage = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
                .ExecuteAsync(async () => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                if (deserializedResponse is Response)
                {
                    response = deserializedResponse;
                    coreMessage = CoreMessageModel.Create(response.RsCode, response.ErrorMessage);

                    if (coreMessage.RsCode == CoreRsCodes.SuccessResult &&
                        (response.AchAsyncGroupCTServiceVO?.SearchAsyncGroupCTServiceVO == null || !response.AchAsyncGroupCTServiceVO.SearchAsyncGroupCTServiceVO.Any()))
                        isRecordNotFound = true;
                }
                else
                {
                    generalVO = deserializedResponse as GeneralVO;
                    coreMessage = CoreMessageModel.Create(generalVO.rsCode, generalVO.errorMessage);
                }

                message = isRecordNotFound ?
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral) :
                            message = await requestManager.GetThirdPartyResultMessages("Core", coreMessage.RsCode);

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    message.FaMessage = string.IsNullOrEmpty(coreMessage?.ErrorMessage) ? message.FaMessage : coreMessage.ErrorMessage;

                var isSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFoundGeneral);

                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);

                if (dispatcherMessage.GetExtraValue<bool>("CommingFromAsyncRequestReport"))
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.InquiaryFinalTrxStatus.End");

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", (int)RsCodeTypes.UnknownError);
            }
        }
    }
}