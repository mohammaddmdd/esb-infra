using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ard.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<GetTokenRequest>();

                requestItem.ValidateRequest();

                if (!dispatcherMessage.Client.IsRedirectAddressValid(requestItem.RedirectAddress))
                    throw new MediatorException("Redirect Address is not valid.", 1637);

                var token = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);

                var expTime = (await requestManager.GetMediatorServiceOption("ArdInvoiceCacheExpirationTime")).ToSafeInt();
                var tokenExpDate = DateTime.Now.AddMinutes(expTime);


                var invoiceModel = new ArdPaymentInvoiceModel
                {
                    Amount = requestItem.Amount,
                    PaymentId = requestItem.PaymentId,
                    RedirectAddress = requestItem.RedirectAddress,
                    SecondPaymentId = requestItem.SecondPaymentId,
                    SrcAccNo = requestItem.SrcAccNo,
                    TransferState = (short)ArdInvoiceTransferState.InvoiceRegistered,
                    EscrowAccNo = requestItem.Version == 2 ? string.Join("#", requestItem.DocumentItemList.Select(a => a.EscrowAccountNumber)) : requestItem.EscrowAccNo,
                    ClientId = dispatcherMessage.ClientId,
                    ClientName = dispatcherMessage.Client.Name,
                    ClientTimeStamp = requestItem.ClientTimeStamp,
                    DestAccList = requestItem.Version == 2 ?
                        JsonConvert.SerializeObject(requestItem.DocumentItemList
                            .Select(b => new DestinationAccountInformation
                            {
                                DestinationComment = b.DestinationComment,
                                AccountNumber = b.DestinationAccountNumber,
                                Amount = b.Amount
                            }).ToList()) :
                        JsonConvert.SerializeObject(requestItem.DestAccList),
                    TokenId = token,
                    EscrowComment = requestItem.EscrowComment,
                    SourceComment = requestItem.SourceComment,
                    CreatedAt = DateTime.Now,
                    TokenExpDate = tokenExpDate,
                    DocumentItemList = requestItem.Version == 2 ?
                        requestItem.DocumentItemList :
                        requestItem.DestAccList.Select(b => new ArdPaymentDocumentItem
                        {
                            DestinationAccountNumber = b.AccountNumber,
                            DestinationComment = b.DestinationComment,
                            EscrowAccountNumber = requestItem.EscrowAccNo,
                            EscrowComment = requestItem.EscrowComment,
                            PaymentId = requestItem.PaymentId,
                            Amount = b.Amount
                        }).ToList(),
                    Version = requestItem.Version
                };

                dispatcherMessage.SetExtraValue("Invoice", invoiceModel);
                dispatcherMessage.SetExtraValue("TokenExpDate", tokenExpDate);
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(invoiceModel.ToJson());
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    Message = message.FaMessage,
                    message.RsCode
                }.ToJson();
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            dispatcherMessage.ContentType = "application/json";

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response.IsSuccess)
                {
                    var paymentInvoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");
                    var tokenExpDate = dispatcherMessage.GetExtraValue<DateTime>("TokenExpDate");
                    paymentInvoice.CreatedAt = response.ResultData;
                    await cacheService.AddArdPaymentInvoice(paymentInvoice, tokenExpDate.Subtract(DateTime.Now));
                    var message = await requestManager.GetResultMessageByRsCode(1);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        Message = message.FaMessage,
                        message.RsCode,
                        Token = paymentInvoice.TokenId,
                        dispatcherMessage.RequestId,
                        RequestDate = DateTime.Now
                    }.ToJson();
                    logger.LogInformation($"Payment token already added. Token: {paymentInvoice.TokenId}");
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode,
                        Token = "",
                        dispatcherMessage.RequestId,
                        RequestDate = DateTime.Now
                    }.ToJson();
                    logger.LogWarning("Payment token cannot save in DB.");
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public class Response
        {
            public int RsCode { get; set; }
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public DateTime ResultData { get; set; }
        }
    }
}
