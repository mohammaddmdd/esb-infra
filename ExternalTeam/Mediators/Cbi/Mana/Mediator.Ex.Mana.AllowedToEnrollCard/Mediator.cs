using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Mana.AllowedToEnrollCard.Models;
using Mediator.Ex.Mana.AllowedToEnrollCard.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Mana.AllowedToEnrollCard.Helpers;
using HeaderHelper = Mediator.Ex.Mana.AllowedToEnrollCard.Helpers.HeaderHelper;

namespace Mediator.Ex.Mana.AllowedToEnrollCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Set(inputRequest);

                dispatcherMessage.EndPointModel.MethodName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.MethodName);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CreateHeaderRequest(dispatcherMessage, requestManager);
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
                Message message;
                List<ErrorItemWithValue> errorItems = null;
                Response response = null;
                Policy<Response>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessedResponse>());

                switch (response)
                {
                    case SuccessedResponse successResponse:
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = Result.Set(message, successResponse).ToJson();
                        break;
                    case FailedResponse failedResponse:
                        switch (failedResponse.Status)
                        {
                            case 400:
                                {
                                    message = await requestManager.GetResultMessageByRsCode(0);
                                    var properties = ExtractInputProperties();
                                    errorItems = (await Task.WhenAll(failedResponse.FailedResult.Select(e => ConvertToErrorItem(requestManager, dispatcherMessage, properties, e)))).ToList();
                                    dispatcherMessage.EndPointResponse = Result.Set(message, errorItems: errorItems).ToJson();
                                    break;
                                }

                            default:
                                message = await requestManager.GetThirdPartyResultMessages(MediatorConst.ManaResourceName, failedResponse.Status.ToString());
                                dispatcherMessage.EndPointResponse = Result.Set(message, errorItems: errorItems).ToJson();
                                break;
                        }
                        break;
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode(0);
                            dispatcherMessage.EndPointResponse = Result.Set(message).ToJson();
                        }
                        break;
                }

                dispatcherMessage.ContentType = MediatorConst.ApplicationJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private static async Task<ErrorItemWithValue> ConvertToErrorItem(IRequestManager requestManager, DispatcherMessage dispatcherMessage, Dictionary<string, string> props, FailedResponseItem item)
        {
            Message errorMessage = new();
            var isNahab = false;
            var nahabInvalidCodes = dispatcherMessage.StaticValues[MediatorConst.NahabInvalidCodes].SplitString(",").ToList();
            if (nahabInvalidCodes != null && nahabInvalidCodes.Any() && nahabInvalidCodes.Any(x => string.Equals(x, item.Code, StringComparison.OrdinalIgnoreCase)))
            {
                isNahab = true;
                errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.NahabResourceName, item.Values.FirstOrDefault().ToString());
            }
            else
                errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.ManaResourceName, item.Code);

            var param = !string.IsNullOrWhiteSpace(item.Param) ? (props.FirstOrDefault(p => p.Key.IndexOf(item.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? item.Param) : null;

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = param,
                ParamPath = param,
                Values = item.Values != null && item.Values.Any() && !isNahab ? item.Values : null
            };
        }

        private static void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var headerKeyValues = new Dictionary<string, string>
            {
                {MediatorConst.Authorization, CreateAuthHeader(dispatcherMessage)},
                {MediatorConst.Host, dispatcherMessage.ApiOptions[MediatorConst.HostName]},
                {MediatorConst.Accept, MediatorConst.ApplicationJson }
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headerKeyValues);

            var manaPrivateKey = dispatcherMessage.ApiOptions[MediatorConst.AcquirerPrivateKey];
            requestManager.SetHarimSignature(dispatcherMessage, manaPrivateKey, null, new[] { MediatorConst.ClientIP, MediatorConst.AcceptVersion, MediatorConst.Authorization, MediatorConst.Accept });
        }

        private static string CreateAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.Username]}:{dispatcherMessage.ApiOptions[MediatorConst.Password]}";
            string authBasic = $"{MediatorConst.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}";
            return authBasic;
        }

        private static Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , nameof(InputRequest.Trace) },
                        { "personType" , nameof(InputRequest.PersonType) },
                        { "code" , nameof(InputRequest.Code) },
                        { "iban" , nameof(InputRequest.Iban) },
                        { "panProduct" , nameof(InputRequest.PanProduct) },
                     };
        }
        #endregion
    }
}
