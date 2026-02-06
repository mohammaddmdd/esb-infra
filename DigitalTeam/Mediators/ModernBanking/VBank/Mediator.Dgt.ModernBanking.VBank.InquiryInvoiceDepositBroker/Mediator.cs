using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Helpers;
using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models;
using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Shared;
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

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker
{
    /// <summary>
    /// ESBDGT-582,ESBDGT-604
    /// سرویس صورت حساب سپرده وکالتی شده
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
                    { ConstVariables.AcceptLanguage, dispatcherMessage.ApiOptions[Settings.AcceptLanguage]}
                };
                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest, logger).ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            List<ResponseInvoiceDepositBroker> invoiceDepositBrokers = null;
            Message message = new Message();
            UnsuccessResponse response = null;

            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    invoiceDepositBrokers = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResponseInvoiceDepositBroker>>();
                    if (invoiceDepositBrokers == null)
                        throw new MediatorException("InquiryInvoiceDepositBrokerSuccessResponseIsNull", (int)RsCodeTypes.UnknownError);

                    if ((invoiceDepositBrokers?.Any()).GetValueOrDefault(false))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.ModernBankingVbankSource, ((int)dispatcherMessage.StatusCode).ToSafeString());
                    else
                    {
                        response = dispatcherMessage.EndPointResponse?.JsonDeserialize<UnsuccessResponse>();
                        if (response == null)
                            throw new MediatorException("InquiryInvoiceDepositBrokerUnsuccessResponseIsNull", (int)RsCodeTypes.UnknownError);

                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.ModernBankingSource, response.Status.ToSafeString());
                        if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Title))
                            message.FaMessage = response.Title;
                    }
                }

                var errors = response?.Errors?.GenerateErrorListItem(logger);
                var isSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFound);
                dispatcherMessage.EndPointResponse = Result.Create(message, errors, invoiceDepositBrokers, isSuccess).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}