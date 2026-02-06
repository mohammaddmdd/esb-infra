using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Shared;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResultModels;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var data = new Dictionary<string, string>
                {
                    {InvoiceBriefConst.TokenIssuer,dispatcherMessage.StaticValues[InvoiceBriefConst.PodIpgTokenIssuer] },
                    {InvoiceBriefConst.Token, dispatcherMessage.ApiOptions[InvoiceBriefConst.PodIpgToken] }
                };
                HeadersHelper.AddHeaders(dispatcherMessage, data);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = InvoiceBriefConst.TextPlainContentType;
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", (int)RsCodeType.OperationFailedProblem);

                var message = !response.HasError.GetValueOrDefault(true)
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(InvoiceBriefConst.SourceName, response?.ErrorCode.ToSafeString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = InvoiceBriefConst.JsonContentType;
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
    }
}
