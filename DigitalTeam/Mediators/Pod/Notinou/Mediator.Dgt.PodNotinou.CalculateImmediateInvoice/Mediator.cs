using Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Helpers;
using Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models;
using Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Shared;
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

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice
{
    /// <summary>
    /// محاسبه هزینه فاکتور لحظه ای برای یک مشتری
    /// ESBDGT-297,ESBDGT-472, ESBDGT-517
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.ApiToken, dispatcherMessage.ApiOptions[Settings.NotinouToken]}
                };

                HeadersHelper.AddHeaders(header, dispatcherMessage);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, logger);
                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{invoiceSettingId}", inputRequest.InvoiceSettingId.ToSafeString());
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("CalculateImmediateInvoiceResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = new Message();
                message = dispatcherMessage.IsSuccessStatusCode ?
                          await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                          await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodNotinouSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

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