using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using System.Text;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Mediator.Psp.ShopChargePurchase
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (IsBadRequest(request))
                    throw new MediatorException("InvalidRequest", 1038);
                var (success, rsCode) = await requestManager.CheckTransactionIdFormat(request.TransactionId, dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException("InvalidTrxFormat", rsCode);
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var shopToken = dispatcherMessage.GetExtraValue<string>("ShopServiceToken");
                if (string.IsNullOrEmpty(shopToken))
                {
                    await cacheService.DeleteKey("ShopToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Psp.ShopGetToken");
                    return;
                }
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { shopToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { shopToken };

                var result = new
                {
                    invoiceId = request.InvoiceId,
                    destMobileNumber = request.DestMobileNumber,
                    sourceMobileNumber = request.SourceMobileNumber,
                    productCode = request.ProductCode,
                    username = mediatorOptions["ShopUsername"],
                    amount = request.Amount,
                    cardNumber = request.CardNumber,
                    profileId = string.Empty,
                    referenceNumber = !string.IsNullOrWhiteSpace(request.ReferenceNumber) ? request.ReferenceNumber : request.InvoiceId,
                    traceNumber = !string.IsNullOrWhiteSpace(request.TraceNumber) ? request.TraceNumber : request.InvoiceId,
                    transactionDate = request.TransactionDate,
                    merchant = new
                    {
                        merchantCode = request.Merchant?.MerchantCode,
                        categoryCode = !string.IsNullOrWhiteSpace(request.Merchant?.CategoryCode) ? request.Merchant?.CategoryCode : "1111",
                        terminalType = request.Merchant?.TerminalType,
                        terminalTypeName = request.Merchant?.TerminalTypeName ?? string.Empty,
                        terminalCode = request.Merchant?.TerminalCode,
                        ip = !string.IsNullOrWhiteSpace(request.Merchant?.Ip) ? request.Merchant?.Ip : "127.0.0.1",
                    },
                    otherParams = request.OtherParams != null && !string.IsNullOrWhiteSpace(request.OtherParams?.NationalCode) ? $@"{{""nationalCode"":""{request.OtherParams.NationalCode}""}}" : string.Empty,

                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = result.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.MediatorInFlowCatch("MediatorInflowExc", ex);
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
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await cacheService.DeleteKey("ShopToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Psp.ShopGetToken");
                    return;
                }
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    throw new MediatorException("UnsuccessfulStatusCode", 1197);
                }
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("SHOP", response.ResponseCode);
                if (message.RsCode == 1 && response.ResponseMessage.ToLower() == "success" && !string.IsNullOrWhiteSpace(response.TransactionId))
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        IsSuccess = true,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            response.InvoiceId,
                            ShopTransactionId = response.TransactionId,
                            response.OtherParams
                        }

                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        IsSuccess = false,
                        Message = message.RsCode == 0 ? response.ResponseMessage : message.FaMessage,
                        ResultData = new
                        {
                            response.InvoiceId,
                            ShopTransactionId = response.TransactionId,
                            response.OtherParams
                        }
                    }.ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.MediatorOutFlowCatch("MediatorOutflowExc", ex);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private bool IsBadRequest(RequestModel request)
        {
            var isValidGregorianDate = DateTime.TryParseExact(request.TransactionDate, "yyyy/MM/dd HH:mm:ss", new CultureInfo("en-US"), DateTimeStyles.None, out var result);
            var terminalType = new List<string>() { "-1", "59", "7", "5", "61", "65", "66", "70", "72", "71", "13", "14", "3", "2", "43", "62", "60", "64", "67", "68", "69", "63", "73" };
            return !terminalType.Contains(request.Merchant?.TerminalType)
                || !isValidGregorianDate || result.Date != DateTime.Now.Date;
        }
    }
}
