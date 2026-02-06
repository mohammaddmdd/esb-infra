using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Shared;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Models;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;
using HeaderHelper = Mediator.Shaparak.Hub.ValidatePaymentConditions.Helpers.HeaderHelper;

namespace Mediator.Shaparak.Hub.ValidatePaymentConditions
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Set(inputRequest);

                CalculateHeaders(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = Const.ContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                List<ErrorItemWithValue> errors = null;

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("HubShaparakServiceHasError", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("HubShaparakResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                if (response.Status.GetValueOrDefault(1) == (int)StatusType.Successful)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                    (message, errors) = await GenerateErrors(dispatcherMessage, requestManager, response);

                var result = Result.Set(message, response, errors);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = Const.ContentType;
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

        #region PrivateMethods

        private void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions[Const.UsernameConfig]}:{dispatcherMessage.ApiOptions[Const.PasswordConfig]}";
            var headersDictionary = new Dictionary<string, string>()
            {
                { Const.Authorization, $"{Const.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}" },
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private async Task<(Message, List<ErrorItemWithValue>)> GenerateErrors(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response)
        {
            var mainMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
            if (response == null || response.Errors == null || !response.Errors.Any())
                return (mainMessage, null);

            var errorList = new List<ErrorItemWithValue>();
            var properties = ExtractInputProperties();
            foreach (var error in response.Errors)
            {
                var mappedError = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(
                       Const.SourceName,
                       error.ErrorCode.ToString(),
                       (int)RsCodeType.InvalidServerResponse,
                       (int)RsCodeType.UnknownError
                       );
                if (!string.IsNullOrEmpty(error.ErrorDescription))
                    mappedError.FaMessage = error.ErrorDescription;

                if (response.Errors.Count == 1)
                    return (mainMessage, null);

                var param = !string.IsNullOrWhiteSpace(error.ReferenceName)
                    ? properties.FirstOrDefault(p => p.Key.IndexOf(error.ReferenceName, StringComparison.OrdinalIgnoreCase) >= 0).Value
                    : null;
                var errorItem = new ErrorItemWithValue
                {
                    Code = mappedError.RsCode,
                    Desc = mappedError.FaMessage,
                    ParamName = param,
                    ParamPath = param,
                    Values = param != null ?  new List<object> { error.OriginalValue }: null
                };
                errorList.Add(errorItem);
            }
            return (mainMessage, errorList);
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "accessAddress" , nameof(InputRequest.AccessAddress) },
                        { "actionType" , nameof(InputRequest.ActionType) },
                        { "agentNationalId" , nameof(InputRequest.AgentNationalId) },
                        { "agentPersonType" , nameof(InputRequest.AgentPersonType) },
                        { "amount" , nameof(InputRequest.Amount) },
                        { "trackingNumber" , nameof(InputRequest.TrackingNumber) },
                        { "iban" , nameof(InputRequest.Iban) },
                        { "localization" , nameof(InputRequest.Localization) },
                        { "mainNationalId" , nameof(InputRequest.MainNationalId) },
                        { "mainPersonType" , nameof(InputRequest.MainPersonType) },
                        { "paymentInstrumentId" , nameof(InputRequest.PaymentInstrumentId) },
                        { "paymentInstrumentType" , nameof(InputRequest.PaymentInstrumentType) },
                        { "signers" , nameof(InputRequest.Signers) },
                        { "cellphoneNumber" , nameof(InputRequest.CellphoneNumber) },
                     };
        }

        #endregion
    }
}
