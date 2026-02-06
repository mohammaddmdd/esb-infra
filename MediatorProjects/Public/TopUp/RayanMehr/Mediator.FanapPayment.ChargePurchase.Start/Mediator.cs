using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.FanapPayment.ChargePurchase.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            try
            {
                var (IsSuccess, TrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, requestItem.ReferenceNumber);
                if (!IsSuccess)
                {
                    logger.MediatorInFlowCatch($"InvalidTransaction - {TrxId}");
                    dispatcherMessage.EndPointResponse = new
                    {
                        invoiceId = requestItem.InvoiceId,
                        responseCode = "-2",
                        responseMessage = "Error On Request Parameters",
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                    return;
                }
                var getTranasction = await requestManager.CheckTransactionIdExistanse(TrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                if (getTranasction.IsExists)
                {
                    logger.MediatorInFlowCatch($"TransactionExisted - {TrxId}");
                    dispatcherMessage.EndPointResponse = new
                    {
                        invoiceId = requestItem.InvoiceId,
                        responseCode = "-2",
                        responseMessage = "Error On Request Parameters",
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                    return;

                }

                if (requestItem.OtherParams == null)
                    requestItem.OtherParams = string.Empty;

                requestItem.OtherParams = requestItem.OtherParams.Replace(" ", "");
                Regex regex = new Regex(@"[Nn]ationalCode:(\w+)");
                var nationalCode = regex.Match(requestItem.OtherParams);

                long.TryParse(requestItem.ReferenceNumber, out long referenceId);
                int.TryParse(requestItem.Amount, out int amount);
                int.TryParse(requestItem.ProductCode, out int productId);
                string rayanMehrRequest = new
                {
                    ReferenceId = referenceId,
                    MobileNumber = requestItem.DestMobileNumber,
                    NationalCode = nationalCode?.Groups[1].ToString(),
                    Amount = amount,
                    UserTid = requestItem.ReferenceNumber,
                    ProductId = productId
                }.ToJson();
                dispatcherMessage.SetExtraValue("RegisterTopUp", rayanMehrRequest);
                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowExc", ex);
                dispatcherMessage.EndPointResponse = new
                {
                    invoiceId = requestItem.InvoiceId,
                    responseCode = "-2",
                    responseMessage = "Error On Request Parameters",
                }.ToJson();
                dispatcherMessage.FlowState = false;
                return;
            }
        }
    }
}
