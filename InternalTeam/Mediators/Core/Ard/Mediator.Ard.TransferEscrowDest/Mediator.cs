using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ard.TransferEscrowDest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
             {
                var invoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");

                if (invoice == null)
                    throw new MediatorException("Payment Not Found.", 1639);

                if (invoice.TransferState != (short)ArdInvoiceTransferState.TransferVerified && invoice.TransferState != (short)ArdInvoiceTransferState.TransferFromEscrowToDestFailed)
                    throw new MediatorException("Invalid Transaction State", 1641);

                IRequestBuilder requestBuilder;
                if (invoice.Version == 2)
                {
                    if (invoice.DocumentItemList.Any(a => string.IsNullOrWhiteSpace(a.EscrowAccountNumber)))
                        throw new MediatorException("Invalid input Data. EscrowAccNumV2", 1642);

                    requestBuilder = new RequestBuilderV2();
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(invoice.EscrowAccNo))
                        throw new MediatorException("Invalid input Data. EscrowAccNumV1", 1642);

                    requestBuilder = new RequestBuilderV1();
                }

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                invoice.TransactionId = getTran.RequestTransactionId;

                var requestXml = await requestBuilder.GenerateEndPointRequest(requestManager, invoice, dispatcherMessage, logger);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = requestXml;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                var transactionObj = new ArdTransaction
                {
                    TransactionId = getTran.TransactionId,
                    BillSerialNumber = invoice.SecondPaymentId,
                    TransferState = invoice.TransferState,
                    SecondaryBillSerialNumber = invoice.SecondPaymentId,
                    EscrowAccNo = invoice.EscrowAccNo,
                    Amount = invoice.Amount,
                    TokenId = invoice.TokenId,
                    SecondPaymentId = invoice.SecondPaymentId,
                    DestAccList = invoice.DestAccList,
                    PaymentId = invoice.PaymentId,
                    ClientId = invoice.ClientId,
                    SrcAccNo = invoice.SrcAccNo,
                    DocumentItemList = invoice.DocumentItemList,
                    Version = invoice.Version
                };

                var transaction = new Transaction<ArdTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.ArdPayment);
                dispatcherMessage.Transactions.Add(transaction);

                dispatcherMessage.SetExtraValue("Invoice", invoice);
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    message.RsCode,
                    IsSuccess = false,
                    Message = message.FaMessage,
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));

            }
            catch (Exception ex)
            {
                dispatcherMessage.ContentType = "application/json";
                logger.MediatorInFlowCatch(ex.Message, ex);
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var transferEscrowDestResult = new TransferEscrowDestResult
            {
                DateTime = DateTime.Now
            };
            var flowState = true;
            Message message;

            try
            {
                var invoice = dispatcherMessage.GetExtraValue<ArdPaymentInvoiceModel>("Invoice");
                invoice.TransferState = (short)ArdInvoiceTransferState.TransferFromEscrowToDestFailed;
                var lastTran = dispatcherMessage.Transactions.Last();
                var transactionObject = (ArdTransaction)lastTran.TransactionObject;

                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    flowState = false;
                    message = await requestManager.GetResultMessageByRsCode(804);
                    transferEscrowDestResult.IsSuccess = false;
                    transferEscrowDestResult.Message = message.FaMessage;
                    transferEscrowDestResult.RsCode = message.RsCode;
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

                    switch (serializedResult)
                    {
                        case Result result:
                            var coreRsCode = result?.list?.FirstOrDefault()?.rsCode;
                            message = await requestManager.GetThirdPartyResultMessages("Core", coreRsCode);
                            if (coreRsCode == "DE_01")
                            {
                                invoice.TransferState = (short)ArdInvoiceTransferState.TransferFromEscrowToDestSucceeded;
                                transferEscrowDestResult.IsSuccess = true;
                            }

                            var secondDocNumber = result?.list?.FirstOrDefault()?.otherValues.GetValue("documentNumber");
                            invoice.SecondDocNumber = secondDocNumber;
                            transferEscrowDestResult.SecondDocNumber = secondDocNumber;
                            transferEscrowDestResult.RsCode = message.RsCode;
                            transferEscrowDestResult.Message = message.FaMessage;
                            transactionObject.ErrorCode = coreRsCode;
                            transactionObject.TransactionCode = result.list?.FirstOrDefault()?.transactionCode ?? "";
                            transactionObject.DocNumber = result.list?.FirstOrDefault()?.otherValues.GetValue("documentNumber");
                            break;
                        case GeneralVO generalVo:
                            transferEscrowDestResult.RsCode = (await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode)).RsCode;
                            transferEscrowDestResult.Message = generalVo.errorMessage;
                            transactionObject.ErrorCode = generalVo.rsCode;
                            break;
                    }
                }

                lastTran.RsCode = transferEscrowDestResult.RsCode;
                transactionObject.TransferState = invoice.TransferState;
                transactionObject.RsCode = transferEscrowDestResult.RsCode;
                transactionObject.SecondDocNumber = transferEscrowDestResult.SecondDocNumber;
                transactionObject.IsSuccess = transferEscrowDestResult.RsCode == 1;
                transactionObject.Message = transferEscrowDestResult.Message;

                dispatcherMessage.SetExtraValue("Invoice", invoice);
            }
            catch (Exception ex)
            {
                flowState = false;
                message = await requestManager.GetResultMessageByRsCode(0);
                transferEscrowDestResult.SecondDocNumber = "";
                transferEscrowDestResult.RsCode = message.RsCode;
                transferEscrowDestResult.Message = message.FaMessage;
                transferEscrowDestResult.IsSuccess = false;
                logger.LogError(ex, ex.Message);
            }
            dispatcherMessage.SetExtraValue("DoPaymentResponse", transferEscrowDestResult.ToJson());
            dispatcherMessage.SetExtraValue("FlowState", flowState);
            dispatcherMessage.SetExtraValue("PaymentState", transferEscrowDestResult.RsCode == 1);
        }
    }
}
