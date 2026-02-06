using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ard.DoArdPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<DoArdPaymentRequest>();

                var ardLock = "DoArdPaymentLock" + requestItem.TokenId;
                dispatcherMessage.SetExtraValue("ArdLock", ardLock);
                await cacheService.GetLock(ardLock);

                var invoice = await cacheService.GetInvoiceByToken(requestItem.TokenId);
                if (invoice == null)
                    throw new MediatorException("Allowed payment time is over.", 1074);

                if (invoice.TransferState != (short)ArdInvoiceTransferState.InvoiceRegistered && invoice.TransferState != (short)ArdInvoiceTransferState.TransferFailed)
                    throw new MediatorException("Payment Exists Already", 1638);

                IDoArdPayment handler;
                if (invoice.Version == 2)
                    handler = invoice.DocumentItemList.All(a => string.IsNullOrWhiteSpace(a.EscrowAccountNumber))
                        ? (IDoArdPayment)new DestinationAccountsPaymentV2()
                        : new EscrowPaymentV2();
                else
                    handler = string.IsNullOrWhiteSpace(invoice.EscrowAccNo) ?
                            (IDoArdPayment)new DestinationAccountsPayment() :
                            new EscrowPayment();


                var getTran = await dispatcherMessage.GetTransactionId(insertDateTime: invoice.CreatedAt);
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                invoice.TransactionId = getTran.RequestTransactionId;

                dispatcherMessage.X_Www_Form_Urlencoded_Content = await handler.GenerateEndPointRequest(requestManager, invoice, dispatcherMessage, logger);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                var mapper = requestManager.GetMapper();
                var transactionObject = mapper.Map<ArdTransaction>(invoice);
                transactionObject.TransactionId = getTran.TransactionId;
                transactionObject.BillSerialNumber = invoice.PaymentId;
                transactionObject.SecondaryBillSerialNumber = invoice.PaymentId;

                var transaction = new Transaction<ArdTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.ArdPayment);

                dispatcherMessage.Transactions.Add(transaction);
                dispatcherMessage.SetExtraValue("Invoice", invoice);

            }
            catch (MediatorException me)
            {
                if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("ArdLock")))
                    await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));

                logger.LogWarning(me, me.Message);
                var message = await requestManager.GetResultMessageByRsCode(me.RsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    message.RsCode,
                    IsSuccess = false,
                    Message = message.FaMessage
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("ArdLock")))
                    await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            ArdPaymentInvoiceModel invoice = null;
            var flowState = true;
            var doArdPaymentResponse = new DoArdPaymentResponse();
            try
            {
                var coreRsCode = "";
                var lastTran = dispatcherMessage.Transactions.Last();
                var transactionObject = (ArdTransaction)lastTran.TransactionObject;
                invoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");
                invoice.TransferState = (short)ArdInvoiceTransferState.TransferFailed;

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                {
                    flowState = false;
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    doArdPaymentResponse = new DoArdPaymentResponse
                    {
                        RsCode = message.RsCode,
                        IsSuccess = message.RsCode == 1,
                        Message = message.FaMessage,
                        TransactionNumber = "",
                        DocNumber = ""
                    };
                }
                else
                {
                    var stringBuilderResult = new StringBuilder();
                    stringBuilderResult.AppendFormat("<Result>");
                    stringBuilderResult.AppendFormat(dispatcherMessage.EndPointResponse);
                    stringBuilderResult.AppendFormat("</Result>");
                    var input = stringBuilderResult.ToString();

                    dynamic serializedResult = null;

                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => serializedResult = await input.XmlDeserialize<Result>());

                    //var invoice = await requestManager.GetArdPaymentInvoiceByTokenId(dispatcherMessage.ClientId, dispatcherMessage.GetExtraValue<string>("TokenId"));
                    switch (serializedResult)
                    {
                        case Result result:
                            var resultObj = result.list?.FirstOrDefault();
                            var documentNumber = resultObj?.otherValues.GetValue("documentNumber");

                            var transactionCode = resultObj?.transactionCode;
                            coreRsCode = resultObj?.rsCode;
                            var message = await requestManager.GetThirdPartyResultMessages("Core", coreRsCode);

                            invoice.DocNumber = documentNumber;

                            doArdPaymentResponse = new DoArdPaymentResponse
                            {
                                RsCode = message.RsCode,
                                IsSuccess = message.RsCode == 1,
                                Message = message.RsCode != 1 && !string.IsNullOrWhiteSpace(resultObj?.errorMessage)
                                    ? resultObj.errorMessage
                                    : message.FaMessage,
                                TransactionNumber = transactionCode ?? "",
                                DocNumber = documentNumber ?? ""
                            };

                            if (coreRsCode == "DE_01")
                            {
                                //var client = await requestManager.GetClientByIdAsync(invoice.ClientId);
                                invoice.TransferState = (short)ArdInvoiceTransferState.VerifyPending;
                                invoice.TransactionTimeout =
                                    dispatcherMessage.Client.ArdInvoiceVerificationTimeout ?? 0;
                            }

                            break;
                        case GeneralVO generalVo:
                            doArdPaymentResponse = new DoArdPaymentResponse
                            {
                                RsCode = (await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode)).RsCode,
                                IsSuccess = false,
                                Message = generalVo.errorMessage,
                            };
                            flowState = false;
                            coreRsCode = generalVo.rsCode;
                            break;
                        default:
                            var resMessage = await requestManager.GetResultMessageByRsCode(0);
                            doArdPaymentResponse = new DoArdPaymentResponse
                            {
                                RsCode = resMessage.RsCode,
                                IsSuccess = false,
                                Message = resMessage.FaMessage,
                            };
                            flowState = false;

                            break;
                    }
                }
                //if (!doArdPaymentResponse.IsSuccess)
                //    dispatcherMessage.FlowState = false;

                lastTran.RsCode = doArdPaymentResponse.RsCode;
                transactionObject.RsCode = doArdPaymentResponse.RsCode;
                transactionObject.TransferState = invoice.TransferState;
                transactionObject.TransactionCode = doArdPaymentResponse.TransactionNumber;
                transactionObject.DocNumber = doArdPaymentResponse.DocNumber;
                transactionObject.IsSuccess = doArdPaymentResponse.IsSuccess;
                transactionObject.ErrorCode = coreRsCode;
                transactionObject.Message = doArdPaymentResponse.Message;

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.EndPointResponse = doArdPaymentResponse.ToJson();
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));

                flowState = false;
                var message = await requestManager.GetResultMessageByRsCode(0);
                doArdPaymentResponse = new DoArdPaymentResponse
                {
                    RsCode = message.RsCode,
                    IsSuccess = false,
                    Message = message.FaMessage
                };
                logger.LogError(ex, ex.Message);
                dispatcherMessage.ContentType = "application/json";
            }

            dispatcherMessage.SetExtraValue("Invoice", invoice);
            dispatcherMessage.SetExtraValue("DoPaymentResponse", doArdPaymentResponse.ToJson());
            dispatcherMessage.SetExtraValue("FlowState", flowState);
            dispatcherMessage.SetExtraValue("PaymentState", doArdPaymentResponse.IsSuccess);
        }
    }
}