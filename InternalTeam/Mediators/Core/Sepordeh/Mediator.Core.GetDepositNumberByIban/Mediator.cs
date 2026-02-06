using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Core.GetDepositNumberByIban.Models;
using Mediator.Core.GetDepositNumberByIban.Helpers;

namespace Mediator.Core.GetDepositNumberByIban
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var ibanFromAnotherMediator = dispatcherMessage.GetExtraValue<string>("IBAN");

                var iban = string.IsNullOrEmpty(ibanFromAnotherMediator)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().IbanNumber
                    : ibanFromAnotherMediator;

                Validator.IbanValidation(iban);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, iban);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResponse = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositNumberVO>());

                if (deserializedResponse is DepositNumberVO depositNumberResponse)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", depositNumberResponse.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, depositNumberResponse);
                        dispatcherMessage.SetExtraValue("DepositNumber", depositNumberResponse.DepositNumber);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(depositNumberResponse.ErrorMessage))
                        {
                            message.FaMessage = depositNumberResponse.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        if (!dispatcherMessage.ApiOptions.TryGetValue("ESB-IN-UsedInBatchService", out string getResult))
                        {
                            if (string.IsNullOrEmpty(getResult) || !getResult.ToSafeBool())
                                dispatcherMessage.FlowState = false;
                        }
                    }
                }
                else
                {
                    var generalResponse = deserializedResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalResponse.rsCode);
                    if (!string.IsNullOrEmpty(generalResponse.errorMessage))
                    {
                        message.FaMessage = generalResponse.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}