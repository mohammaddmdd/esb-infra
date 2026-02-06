using Mediator.Dgt.Pod.SSO.EditUser.Helpers;
using Mediator.Dgt.Pod.SSO.EditUser.Models;
using Mediator.Dgt.Pod.SSO.EditUser.Shared;
using Microsoft.Extensions.Logging;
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
using System.Web;

namespace Mediator.Dgt.Pod.SSO.EditUser
{
    /// <summary>
    /// ESBDGT-478, ESBDGT-480
    /// ویرایش اطلاعات کاربر بدون توکن
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");
                var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() : impureInputRequest.JsonDeserialize<InputRequest>();

                var authorizationValue = $"{dispatcherMessage.ApiOptions[Settings.ClientId]}:{dispatcherMessage.ApiOptions[Settings.ClientSecret]}";
                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization,$"Basic {Convert.ToBase64String(authorizationValue.ConvertToBytes())}"},
                    { ConstVariables.AcceptLanguage, dispatcherMessage.ApiOptions[Settings.AcceptLanguage]}
                };
                HeaderHelpers.AddOrUpdateRange(requestHeaders, dispatcherMessage);

                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{identity}", inputRequest.Identity);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest, dispatcherMessage.GetExtraValue<bool>($"{ConstVariables.IsNationalCodeTrust}"), logger);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateOutFlow");

                Message message = null;
                Response response = null;

                if (dispatcherMessage.IsSuccessStatusCode)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                else
                {
                    response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("EditUserResponseIsNull", (int)RsCodeTypes.UnknownError);

                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                    var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                    if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                        message.FaMessage = response.ErrorDescription.ToSafeString();

                    if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.ErrorDescription))
                        message.FaMessage = response.ErrorDescription;
                }

                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse.ToSafeString());
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                logger.LogInformation($"EditUserEsbResultIsCreated-FlowChangedTo: {ConstVariables.EditUserResultMediator}");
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