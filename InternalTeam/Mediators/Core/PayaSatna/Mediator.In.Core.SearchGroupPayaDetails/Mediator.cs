using Mediator.In.Core.SearchGroupPayaDetails.Models;
using Mediator.In.Core.SearchGroupPayaDetails.Shared;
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

namespace Mediator.In.Core.SearchGroupPayaDetails
{
    /// <summary>
    /// جستجوی گروهی پایا
    /// ESBDGT-157
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isNewPayaSystem = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var value) && value.ToSafeBool();
                logger.LogInformation($"NewPayaSystem config is: {isNewPayaSystem}");
                if (isNewPayaSystem)
                {
                    dispatcherMessage.ModuleApiSteps.First(step => step.NameSpace.ToUpper() == dispatcherMessage.GetMediatorName()).MediatorStepKind = MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/Paya/SearchGroupDetails";

                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    dispatcherMessage.SecondaryBodyBytes = inputRequest.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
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
                }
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
                var isNewPayaSystem = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var value) && value.ToSafeBool();
                if (!isNewPayaSystem)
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
                   
                }
                else
                {
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                   
                }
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