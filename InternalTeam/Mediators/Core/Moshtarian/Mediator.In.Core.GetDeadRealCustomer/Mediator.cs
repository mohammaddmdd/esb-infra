using Mediator.In.Core.GetDeadRealCustomer.Helpers;
using Mediator.In.Core.GetDeadRealCustomer.Models;
using Mediator.In.Core.GetDeadRealCustomer.Shared;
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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.GetDeadRealCustomer
{
    /// <summary>
    /// ESBDGT-300
    /// استعلام مشتریان فوت شده پاد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                List<ErrorItemWithValue> errors = new List<ErrorItemWithValue>();

                if (inputRequest.BothPropsHasValue())
                {
                    errors.AddRange(ExceptionHelper.GenerateErrors((int)RsCodeTypes.JustOneItemMustFill, ConstVariables.PropertyCustomerNumber, ConstVariables.PropertyCustomerNumber, null));
                    errors.AddRange(ExceptionHelper.GenerateErrors((int)RsCodeTypes.JustOneItemMustFill, ConstVariables.PropertyNationalCode, ConstVariables.PropertyNationalCode, null));
                }
                else if (inputRequest.NoPropHasValue())
                {
                    errors.AddRange(ExceptionHelper.GenerateErrors((int)RsCodeTypes.OnePrarameterIsMandatory, ConstVariables.PropertyCustomerNumber, ConstVariables.PropertyCustomerNumber, null));
                    errors.AddRange(ExceptionHelper.GenerateErrors((int)RsCodeTypes.OnePrarameterIsMandatory, ConstVariables.PropertyNationalCode, ConstVariables.PropertyNationalCode, null));
                }
                if (errors.Any())
                    throw new MediatorException("InputRequestPropertyInvalid", (int)RsCodeTypes.WrongInputParameters, errors);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[Settings.Username],
                                                                                                     dispatcherMessage.ApiOptions[Settings.Password],
                                                                                                     dispatcherMessage.ApiOptions[Settings.IP]);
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
                Message message = null;
                CoreMessage coreMessage = null;
                Response response = null;
                GeneralVO generalVO = null;
                bool? isLiveCustomer = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
                .ExecuteAsync(async () => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                if (deserializedResponse is Response)
                {
                    response = deserializedResponse;
                    coreMessage = CoreMessage.Create(response.RsCode, response.ErrorMessage);
                    isLiveCustomer = response.IsLiveStatus.ToNullableBool();
                }
                else
                {
                    generalVO = deserializedResponse as GeneralVO;
                    coreMessage = CoreMessage.Create(generalVO.rsCode, generalVO.errorMessage);
                }

                if (coreMessage.RsCode.ToSafeString() == CoreRsCodes.SuccessCoreRsCode)
                {
                    message = isLiveCustomer == false
                        ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                        : await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.PodCustomerIsAlive);
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, coreMessage.RsCode.ToSafeString());
                    message.FaMessage = string.IsNullOrEmpty(coreMessage?.ErrorMessage) ? message.FaMessage : coreMessage.ErrorMessage;
                }

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    response = null;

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
