using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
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

namespace Mediator.Ard.GetInvoice
{
    public class Mediator : IMediator
    {

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<Request>();

                if (string.IsNullOrWhiteSpace(requestItem.TokenId))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                }
                else if (dispatcherMessage.MediatorNamespaces.Any(x => new string[] { "Mediator.Ard.CancelTransaction", "Mediator.Ard.TransferEscrowDest" }.Contains(x)))
                {
                    var ardLock = "ArdLock" + requestItem.TokenId;
                    dispatcherMessage.SetExtraValue("ArdLock", ardLock);
                    await cacheService.GetLock(ardLock);
                }
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                    if (response.IsSuccess)
                    {
                        var invoice = response.ResultData;
                        if (invoice.TransferState != (short)ArdInvoiceTransferState.TokenExpired)
                            await cacheService.UpdateArdPaymentInvoice(invoice);

                        var destAccList = invoice.DestAccList.JsonDeserialize<List<DestinationAccountInformation>>();


                        dispatcherMessage.SetExtraValue("Invoice", response.ResultData);
                        if (invoice.Version == 2)
                            dispatcherMessage.EndPointResponse = new
                            {
                                Token = invoice.TokenId,
                                TransferResult = invoice.TransferState,
                                SourceAccountNumber = invoice.SrcAccNo,
                                invoice.DocNumber,
                                invoice.SecondDocNumber,
                                TotalAmount = invoice.Amount,
                                invoice.DocumentItemList,
                                response.RsCode,
                                response.Message,
                                invoice.SourceComment,
                                invoice.PaymentId,
                                IPGRegisterDate = invoice.CreatedAt.ToString("yyyy/MM/dd-HH:mm:ss"),
                                IsSuccess = true
                            }.ToJson();
                        else if (string.IsNullOrWhiteSpace(invoice.EscrowAccNo))
                            dispatcherMessage.EndPointResponse = new
                            {
                                Token = invoice.TokenId,
                                TransferResult = invoice.TransferState,
                                SourceAccountNumber = invoice.SrcAccNo,
                                invoice.DocNumber,
                                TotalAmount = invoice.Amount,
                                invoice.PaymentId,
                                DestinationTransferInfoList = destAccList,
                                response.RsCode,
                                response.Message,
                                invoice.SourceComment,
                                invoice.EscrowComment,
                                IPGRegisterDate = invoice.CreatedAt.ToString("yyyy/MM/dd-HH:mm:ss"),
                                IsSuccess = true
                            }.ToJson();
                        else
                            dispatcherMessage.EndPointResponse = new
                            {
                                Token = invoice.TokenId,
                                TransferResult = invoice.TransferState,
                                SourceAccountNumber = invoice.SrcAccNo,
                                EscrowAccountNumber = invoice.EscrowAccNo,
                                invoice.DocNumber,
                                invoice.SecondDocNumber,
                                TotalAmount = invoice.Amount,
                                invoice.PaymentId,
                                invoice.SecondPaymentId,
                                DestinationTransferInfoList = destAccList,
                                response.RsCode,
                                response.Message,
                                invoice.SourceComment,
                                invoice.EscrowComment,
                                IPGRegisterDate = invoice.CreatedAt.ToString("yyyy/MM/dd-HH:mm:ss"),
                                IsSuccess = true
                            }.ToJson();
                        logger.LogInformation($"Token found in db. Token: {invoice.TokenId}");
                    }
                    else
                    {
                        await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));

                        var message = await requestManager.GetResultMessageByRsCode(4);
                        SetFailedResponse(dispatcherMessage, message);
                        logger.LogInformation("cannot found Token in db and redis.");
                    }
                }
                else
                {
                    await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));

                    var message = await requestManager.GetResultMessageByRsCode(804);
                    SetFailedResponse(dispatcherMessage, message);
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("ArdLock"));
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void SetFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                message.RsCode
            }.ToJson();
            dispatcherMessage.FlowState = false;
        }

        class Request
        {
            public string TokenId { get; set; }
        }
        public class Response
        {
            public int RsCode { get; set; }
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public ArdPaymentInvoiceModel ResultData { get; set; }
        }
        public class DestinationAccountInformation
        {
            public string AccountNumber { get; set; }
            public long Amount { get; set; }
            public string DestinationComment { get; set; }

        }
    }
}
