using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.GeneralModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ArdTransaction = ServiceBus.ApiGateway.BTM.Models.ArdTransaction;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;


namespace ServiceBus.ApiGateway.BTM.Controller
{
    [Route("BTM/Ard")]
    [ApiController]
    public class ArdController : BaseApiController
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly TransactionController _transactionController;

        public ArdController(
            IOptions<Options> options,
            TransactionsContext context,
            ILogger<ArdController> logger,
            IReverseHandler reverseHandler,
            IProcessReverseResponse processServiceCall,
            TransactionController transactionController) : base(context, logger)
        {
            _options = options.Value;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
            _transactionController = transactionController;
        }

        [Route("AddUpdateInvoice")]
        [HttpPost]
        public async Task<ApiResult<bool>> AddUpdateInvoice(ArdPaymentInvoiceModel input)
        {
            logger.LogInformation($"Tid- {input?.TokenId} - Try to AddUpInv req: {input.ToJson()}");
            ApiResult<bool> result;
            try
            {
                if (input != null)
                {
                    var invoice = Context.ArdPaymentInvoices.SingleOrDefault(a => a.TokenId == input.TokenId);
                    if (invoice != null)
                    {
                        if (input.TransferState == (int)ArdInvoiceTransferState.TransferVerified && invoice.ExpirationTime <= DateTime.Now)
                            return await ApiResultFailed<bool>.Create("زمان مجاز جهت تایید خرید به اتمام رسیده است.", 1038);

                        invoice.TransferState = input.TransferState;
                        invoice.DocNumber = input.DocNumber;
                        invoice.SecondDocNumber = input.SecondDocNumber;

                        if (invoice.TransferState == (int)ArdInvoiceTransferState.VerifyPending)
                            invoice.ExpirationTime = DateTime.Now.AddSeconds(input.TransactionTimeout == 0 ? _options.Job.Ard.TransactionTimeout.TotalSeconds :
                                input.TransactionTimeout);
                    }
                    else
                    {
                        await Context.ArdPaymentInvoices.AddAsync(new ArdPaymentInvoice
                        {
                            TransferState = input.TransferState,
                            ClientId = input.ClientId,
                            Amount = input.Amount,
                            TokenId = input.TokenId,
                            DocNumber = input.DocNumber,
                            PaymentId = input.PaymentId,
                            SecondDocNumber = input.SecondDocNumber,
                            SecondPaymentId = input.SecondPaymentId,
                            DestAccList = input.DestAccList,
                            ClientTimeStamp = input.ClientTimeStamp,
                            CreatedAt = input.CreatedAt == DateTime.MinValue ? DateTime.Now : input.CreatedAt,
                            CreatedBy = input.CreatedBy,
                            EscrowAccNo = input.EscrowAccNo,
                            SrcAccNo = input.SrcAccNo,
                            EscrowComment = input.EscrowComment,
                            SourceComment = input.SourceComment,
                            InvoiceId = input.InvoiceId,
                            RedirectAddress = input.RedirectAddress,
                            UpdatedAt = input.UpdatedAt == DateTime.MinValue ? DateTime.Now : input.UpdatedAt,
                            UpdatedBy = input.UpdatedBy,
                            Version = input.Version,
                            TokenExpDate = input.TokenExpDate,
                            ArdPaymentInvoiceItems = input.DocumentItemList?.Select(a => new ArdPaymentInvoiceItem()
                            {
                                Amount = a.Amount,
                                DestinationAccountNumber = a.DestinationAccountNumber,
                                DestinationComment = a.DestinationComment,
                                EscrowAccountNumber = a.EscrowAccountNumber,
                                EscrowComment = a.EscrowComment,
                                PaymentId = a.PaymentId,
                                CreatedAt = input.CreatedAt == DateTime.MinValue ? DateTime.Now : input.CreatedAt,
                                CreatedBy = input.CreatedBy,
                                UpdatedAt = input.CreatedAt == DateTime.MinValue ? DateTime.Now : input.CreatedAt,
                                UpdatedBy = input.UpdatedBy,
                                Version = input.Version
                            }).ToList()
                        });
                    }

                    await Context.SaveChangesAsync();

                    result = await ApiResultSuccess<bool>.Create(true);
                }
                else
                    result = await ApiResultFailed<bool>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Tid- {input?.TokenId} - {ex.Message}");
                result = await ApiResultFailed<bool>.Create();
            }

            logger.LogInformation($"Tid- {input?.TokenId} - AddUpInv finished. res: {result?.RsCode}");

            return result;
        }

        [HttpPost]
        [Route(template: "GetInvoice")]
        public async Task<ApiResult<ArdPaymentInvoice>> GetInvoice(ArdPaymentInvoiceModel input)
        {
            logger.LogInformation(message: "Tid-" + input?.TokenId + $" Try to GetInv req: {input.ToJson()}");
            ApiResult<ArdPaymentInvoice> result;
            try
            {
                if (input != null)
                {
                    var invoice = Context.ArdPaymentInvoices.Include("ArdPaymentInvoiceItems")
                        .SingleOrDefault(predicate: a => a.TokenId == input.TokenId);
                    if (invoice == null)
                        result = await ApiResultFailed<ArdPaymentInvoice>.Create(message: "اطلاعات ورودي اشتباه مي باشد", rsCode: 1038);
                    else
                    {
                        if (invoice.TransferState == (short)ArdInvoiceTransferState.InvoiceRegistered && invoice.TokenExpDate < DateTime.Now)
                            invoice.TransferState = (short)ArdInvoiceTransferState.TokenExpired;
                        if (invoice.TransferState == (short)ArdInvoiceTransferState.TransferFailed)
                        {

                            var transactions = Context.ArdTransactions.Where(predicate: a => a.TokenId == invoice.TokenId && a.State == ArdInvoiceTransferState.TransferFailed);
                            var lastTrx = transactions.FirstOrDefault(predicate: a => a.InsertDate == transactions.Max(b => b.InsertDate));

                            if (lastTrx != null && !string.IsNullOrWhiteSpace(value: lastTrx.Message))
                                result = await ApiResultSuccess<ArdPaymentInvoice>.Create(data: invoice, message: lastTrx.Message);
                            else
                                result = await ApiResultSuccess<ArdPaymentInvoice>.Create(data: invoice);

                        }
                        else
                            result = await ApiResultSuccess<ArdPaymentInvoice>.Create(data: invoice);
                    }
                }
                else
                    result = await ApiResultFailed<ArdPaymentInvoice>.Create(message: "اطلاعات ورودي اشتباه مي باشد", rsCode: 1038);
            }
            catch (Exception ex)
            {
                logger.LogError(exception: ex, message: $"Tid- {input?.TokenId} - {ex.Message}");
                result = await ApiResultFailed<ArdPaymentInvoice>.Create();
            }

            logger.LogInformation(message: $"Tid- {input?.TokenId} - GetInv finished. res:{result?.RsCode}");

            return result;
        }


        [HttpPost]
        [Route("CancelTransaction")]
        public async Task<ApiResult<ArdPaymentInvoice>> CancelTransaction(ArdPaymentInvoiceModel input)
        {
            logger.LogInformation($"Tid- {input?.TokenId} - Try to CancelTransaction req: {input.ToJson()}");
            ApiResult<ArdPaymentInvoice> result = null;
            try
            {
                if (input != null)
                {
                    var invoice = await Context.ArdPaymentInvoices.SingleOrDefaultAsync(a => a.TokenId == input.TokenId);
                    if (invoice == null)
                        result = await ApiResultFailed<ArdPaymentInvoice>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);
                    else
                    {
                        var ardTransaction = await Context.ArdTransactions.FirstOrDefaultAsync(a => a.TokenId == invoice.TokenId && a.State == ArdInvoiceTransferState.VerifyPending);
                        if (ardTransaction == null)
                            result = await ApiResultFailed<ArdPaymentInvoice>.Create("وضعیت تراکنش معتبر نمی باشد", 1641);
                        else
                        {
                            var doReverse = await new ArdReverseManager(_options, _logger, _reverseHandler, _processServiceCall).DoReverseVer02(ardTransaction.RequestId, ardTransaction.TransactionId, ardTransaction.TransactionId);

                            if (doReverse.IsSuccess)
                            {
                                input.SecondDocNumber = invoice.SecondDocNumber = ((ArdReverseResult)doReverse.ReverseResult).SecondDocNumber;
                                input.TransferState = invoice.TransferState = (int)ArdInvoiceTransferState.ReverseSucceeded;
                                var invoiceUpdate = await AddUpdateInvoice(input);
                                if (invoiceUpdate.IsSuccess)
                                {
                                    var trxUpdate = await _transactionController.UpdateState(
                                         new UpdateTransactionStateModel
                                         {
                                             State = TransactionState.Reversed,
                                             TransactionId = ardTransaction.TransactionId,
                                             ReversedObject = doReverse.ReverseResult.ToSafeJson(),
                                             TransactionKindReversed = TransactionKind.ArdPayment.ToString()
                                         });

                                    if (trxUpdate.IsSuccess)
                                        result = await ApiResultSuccess<ArdPaymentInvoice>.Create(invoice);
                                    else
                                        result = await ApiResultFailed<ArdPaymentInvoice>.Create(trxUpdate.Message, trxUpdate.RsCode);
                                }
                                else
                                    result = await ApiResultFailed<ArdPaymentInvoice>.Create(invoiceUpdate.Message, invoiceUpdate.RsCode);
                            }
                            else
                            {
                                if (doReverse.ReverseResult is ArdReverseResult castModel)
                                    result = await ApiResultFailed<ArdPaymentInvoice>.Create(castModel.Message);
                                else
                                    result = await ApiResultFailed<ArdPaymentInvoice>.Create("وضعیت تراکنش معتبر نمی باشد", 1641);
                            }
                        }
                    }
                }
                else
                    result = await ApiResultFailed<ArdPaymentInvoice>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Tid- {input?.TokenId} - {ex.Message}");
                result = await ApiResultFailed<ArdPaymentInvoice>.Create();
            }

            logger.LogInformation($"Tid- {input?.TokenId} - CancelTrx finished. res:{result?.RsCode}");
            return result;
        }

    }
}