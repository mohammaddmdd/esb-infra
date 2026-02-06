using Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Models;
using Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Shared;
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
using HeaderHelper = Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Wallet = dispatcherMessage.ApiOptions["Dgt-PodPodiumPayAnyInvoiceByCredit-Wallet"];

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", inputRequest.Token},
                    { "_token_issuer_", dispatcherMessage.ApiOptions["Dgt-PodPodiumPayAnyInvoiceByCredit-TokenIssuer"] },
                    { "_ott_", dispatcherMessage.GetExtraValue<string>("PodIpgOtt") },
                    { "Content-Type", ConstVariables.ContentTypeUrlEncoded }
                };

                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions["Dgt-PodPodiumPayAnyInvoiceByCredit-ScProductId"],
                    dispatcherMessage.ApiOptions["Dgt-PodPodiumPayAnyInvoiceByCredit-ScApiKey"]);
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
                    throw new MediatorException("PayAnyInvoiceByCreditIsNull", (int)RsCodesTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true))
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodesTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages("PodPodiumPayAnyInvoiceByCredit", response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues["PayAnyInvoiceByCreditDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodesTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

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
                throw new MediatorException(ex.Message, (int)RsCodesTypes.UnknownError);
            }
        }
    }
}
