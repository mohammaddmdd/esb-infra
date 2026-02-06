using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.Hub.CustomerAgentInquiry.Models;
using Mediator.Shaparak.Hub.CustomerAgentInquiry.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.Hub.CustomerAgentInquiry.Models.SubModels;
using HeaderHelper = Mediator.Shaparak.Hub.CustomerAgentInquiry.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Shaparak.Hub.CustomerAgentInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Set(inputRequest);

                var username = dispatcherMessage.ApiOptions[Const.ExHubCustomerAgentInquiryUsername];
                var password = dispatcherMessage.ApiOptions[Const.ExHubCustomerAgentInquiryPassword];

                GenerateHeader(dispatcherMessage, username, password);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message = null;
                List<ErrorItemWithValue> errors = null;

                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("HubShaparakServiceHasError", 4129);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("HubShaparakResponseIsNull", 4129);

                var isSuccess = response.Status.GetValueOrDefault(1) == 2;
                if (isSuccess)
                    message = await requestManager.GetResultMessageByRsCode(1);
                else
                    (message, errors) = await GenerateErrors(requestManager, response.Errors);

                var result = Result.Set(message, isSuccess ? response : null, errors);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void GenerateHeader(DispatcherMessage dispatcherMessage, string username, string password)
        {
            var auth = $"{username}:{password}";
            HeaderHelper.AddHeaders(dispatcherMessage, new Dictionary<string, string>()
                {
                    { "Authorization", $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" }
                }
            );
        }

        private async Task<(Message rootMessage, List<ErrorItemWithValue> errors)> GenerateErrors(IRequestManager requestManager, List<ResponseError> errors)
        {
            var rootMessage = await requestManager.GetResultMessageByRsCode(4129);

            if (errors == null || !errors.Any())
                return (rootMessage, null);

            var errorList = new List<ErrorItemWithValue>();
            var properties = ExtractInputProperties();

            foreach (var error in errors)
            {
                var message = await requestManager.GetThirdPartyResultMessages("HubShaparakRemote", error.ErrorCode.GetValueOrDefault(0).ToSafeString());
                if (message.RsCode == 0)
                {
                    message.RsCode = 4129;
                    if (!string.IsNullOrEmpty(error.ErrorDescription))
                        message.FaMessage = error.ErrorDescription;
                    else
                        message.FaMessage = (await requestManager.GetResultMessageByRsCode(4129)).FaMessage;
                }

                if (!string.IsNullOrWhiteSpace(error.ReferenceName))
                {
                    var refName = error.ReferenceName.SplitString(":").ToList();

                    foreach (var item in refName)
                    {
                        var param = properties.FirstOrDefault(p => p.Key.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? item;

                        errorList.Add(new ErrorItemWithValue
                        {
                            Code = message.RsCode,
                            Desc = message.FaMessage,
                            ParamName = param,
                            ParamPath = param,
                            Values = new List<object> { error.OriginalValue }
                        });
                    }
                }
                else if (errors.Count == 1)
                    return (message, null);
                else
                {
                    errorList.Add(new ErrorItemWithValue
                    {
                        Code = message.RsCode,
                        Desc = message.FaMessage,
                        Values = new List<object> { error.OriginalValue }
                    });
                }
            }

            return (rootMessage, errorList);
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trackingNumber" , nameof(InputRequest.TrackingNumber) },
                        { "actionType" , nameof(InputRequest.ActionType) },
                        { "mainPersonType" , nameof(InputRequest.MainPersonType) },
                        { "mainNationalId" , nameof(InputRequest.MainNationalId) },
                        { "agentPersonType" , nameof(InputRequest.AgentPersonType) },
                        { "agentNationalId" , nameof(InputRequest.AgentNationalId) },
                        { "iban" , nameof(InputRequest.Iban) },
                        { "amount" , nameof(InputRequest.Amount) },
                        { "localization" , nameof(InputRequest.Localization) },
                        { "cellphoneNumber" , nameof(InputRequest.CellphoneNumber) },
                        { "accessAddress" , nameof(InputRequest.AccessAddress) }
                     };
        }

        #endregion
    }
}
