using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using Mediator.ShahkarPlus.Models;
using Mediator.ShahkarPlus.Shared;
using Mediator.ShahkarPlus.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.ShahkarPlus.Helpers.HeaderHelper;

namespace Mediator.ShahkarPlus
{
    /// <summary>
    /// ESBEX-2851
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var isNew = dispatcherMessage.EndPointModel.EndPointUri.IndexOf("/rest", StringComparison.OrdinalIgnoreCase) < 0;

                var requestBody = dispatcherMessage.GetExtraValue<string>(ConstVariables.ShahkarRequest);
                if (string.IsNullOrEmpty(requestBody))
                    requestBody = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = requestBody.JsonDeserialize<InputRequest>();

                inputRequest.RequestId = CommonHelper.CreatRequestId(SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.ShahkarProviderCode]);
                dispatcherMessage.SetExtraValue(ConstVariables.RequestId, inputRequest.RequestId);

                if (isNew)
                {
                    var gsbAuth = $"{SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.GsbServiceAuthUserName]}:{SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.GsbServiceAuthPassword]}";

                    CreateNewRequest(
                        dispatcherMessage,
                        gsbAuth,//gsb
                        SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.ShahkarAuthUsername], //shahkar
                        SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.ShahkarAuthPassword] //shahkar
                        );
                }
                else
                {
                    var shahkarAuth = $"{SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.ShahkarAuthUsername]}:{SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.ShahkarAuthPassword]}";

                    CreateOldRequest(
                        dispatcherMessage,
                        shahkarAuth, //shahkar
                        SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.ShahkarUsername],//gsb
                        SystemSettings.RequestManagerOptions.MediatorOptions[ConstVariables.ShahkarPassword]//gsb
                        );
                }

                var outputRequest = OutputRequest.Set(inputRequest);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.JsonContentType;
                dispatcherMessage.SetExtraValue(ConstVariables.ShahkarResponse, string.Empty);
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
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateOutFlow");

                dispatcherMessage.SetExtraValue(ConstVariables.ShahkarStatusCode, dispatcherMessage.StatusCode);

                if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    dispatcherMessage.ApiOptions.TryGetValue(ConstVariables.Message, out var message);
                    dispatcherMessage.ApiOptions.TryGetValue(ConstVariables.MessageCode, out var messageCode);

                    if (!string.IsNullOrWhiteSpace(message) && !string.IsNullOrWhiteSpace(messageCode))
                    {
                        var esbResult = InternalServerErrorResult.Create(message, messageCode);
                        dispatcherMessage.EndPointResponse = esbResult.ToSafeJson();
                    }
                }
                
                dispatcherMessage.SetExtraValue(ConstVariables.ShahkarResponse, dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = ConstVariables.JsonContentType;
                logger.LogInformation($"ShahkarResponseSetAsExtraValue");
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

        private static void CreateNewRequest(DispatcherMessage dispatcherMessage, string gsbAuth, string shahkarUser, string shahkarPass)
        {
            var reqHeaders = new Dictionary<string, string>
                {
                     { ConstVariables.Authorization, $"{ConstVariables.Basic} {Convert.ToBase64String(gsbAuth.ConvertToBytes())}" },
                     { ConstVariables.ExtUsername, shahkarUser },
                     { ConstVariables.ExtPassword, shahkarPass }
                };

            HeaderHelper.AddHeaders(dispatcherMessage, reqHeaders);
        }

        private static void CreateOldRequest(DispatcherMessage dispatcherMessage, string shahkarAuth, string gsbUser, string gsbPass)
        {
            var reqHeaders = new Dictionary<string, string>
            {
                { ConstVariables.Authorization, $"{ConstVariables.Basic} {Convert.ToBase64String(shahkarAuth.ConvertToBytes())}" }
            };

            HeaderHelper.AddHeaders(dispatcherMessage, reqHeaders);

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { ConstVariables.Username, gsbUser },
                { ConstVariables.Password, gsbPass}
            };
        }

        #endregion
    }
}