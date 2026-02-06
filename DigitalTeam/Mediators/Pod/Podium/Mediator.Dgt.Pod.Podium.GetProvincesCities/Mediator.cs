using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.RequestModels;
using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResultModels;
using Mediator.Dgt.Pod.Podium.GetProvincesCities.Shared;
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
using HeaderHelper = Mediator.Dgt.Pod.Podium.GetProvincesCities.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.Podium.GetProvincesCities
{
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


                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_",dispatcherMessage.ApiOptions["PodToken"]},
                    { "_token_issuer_",dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-TokenIssuer"]},
                    { "Content-Type", ConstVariables.ContentTypeUrlEncoded }
                };

                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(
                    inputRequest,
                    dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-ScProductId"],
                    dispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-ScApiKey"]
                  );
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
                throw new MediatorException(ex.Message, (int)RsCodesTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("GetProvincesCitiesIsNull", (int)RsCodesTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true))
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodesTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues["GetProvincesCitiesDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodesTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;


            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodesTypes.UnknownError);
            }
        }
    }
}
