using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Helpers;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Helpers.HeaderHelper;
namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit
{
    /// <summary>
    /// ESBDGT-41 , ESBDGT-262 , ESBDGT-344
    /// استعلام حساب-سیاق
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestFromSteps = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var inputRequest = string.IsNullOrWhiteSpace(inputRequestFromSteps) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    inputRequestFromSteps.JsonDeserialize<InputRequest>();
                inputRequest.ValidateOnPropertyExists();
                inputRequest.Iban = inputRequest.Iban.RemoveIBansIR(logger);

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken] },
                    { ConstVariables.KeyTokenIssuer, dispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] }
                };
                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);
                dispatcherMessage.ContentType = ConstVariables.ContetTypePlainText;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException mex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("InquiryPodDepositIsNull", (int)RsCodes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true)) ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSiaghSource, response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.InquiryPodDepositDuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = ConstVariables.ContetTypeApplicationJson;
            }
            catch (MediatorException mex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodes.UnknownError);
            }
        }
    }
}
