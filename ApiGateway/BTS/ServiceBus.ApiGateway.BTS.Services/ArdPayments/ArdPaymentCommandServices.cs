using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.ArdPayments.Entities;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Domain;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;
using ServiceBus.ApiGateway.BTS.ApplicationService.ArdPayments.Repositories;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Commands;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Services;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands;
using ServiceBus.ApiGateway.Core.Business.Enums;
using SharedLibrary_Temp;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.ArdPayments
{
    public class ArdPaymentCommandServices : IArdPaymentCommandServices
    {
        #region properties & constructors

        private ILogger<ArdPaymentCommandServices> Logger { get; }
        private readonly Options _options;

        private readonly IArdPaymentInvoiceCommandRepository _ardPaymentInvoiceRepository;
        private readonly IGeneralReverseManager _generalReverseManager;
        private readonly ITransactionCommandServices _transactionCommandServices;
        private readonly IMapper _mapper;

        public ArdPaymentCommandServices(
            ILogger<ArdPaymentCommandServices> logger,
            Options options,
            IArdPaymentInvoiceCommandRepository ardPaymentInvoiceRepository,
            IGeneralReverseManager generalReverseManager,
            ITransactionCommandServices transactionCommandServices, IMapper mapper)
        {
            Logger = logger;
            _options = options;
            _ardPaymentInvoiceRepository = ardPaymentInvoiceRepository;
            _generalReverseManager = generalReverseManager;
            _transactionCommandServices = transactionCommandServices;
            _mapper = mapper;
        }

        #endregion 

        public async Task<ApiResult<DateTime>> AddUpdateInvoice(AddOrUpdateArdPaymentInvoiceCommand command)
        {
            Logger.LogInformation($"Tid- {command?.TokenId} - Try to AddUpInv req: {command.ToJson()}");
            ApiResult<DateTime> result;
            var insertDate = DateTime.Now;
            try
            {
                if (command != null)
                {               
                    var invoice = await _ardPaymentInvoiceRepository.GetByTokenId(command.TokenId);
                    if (invoice != null)
                    {
                        if (command.OldState != null && command.OldState != invoice.TransferState)
                            return await ApiResultFailed<DateTime>.Create("وضعیت تراکنش نامعتبر است", 1641);

                        if (command.TransferState == (int)ArdInvoiceTransferState.TransferVerified && invoice.ExpirationTime <= DateTime.Now)
                            return await ApiResultFailed<DateTime>.Create("زمان مجاز جهت تایید خرید به اتمام رسیده است.", 1038);

                        invoice.TransferState = command.TransferState;
                        invoice.DocNumber = command.DocNumber;
                        invoice.SecondDocNumber = command.SecondDocNumber;

                        if (invoice.TransferState == (short)ArdInvoiceTransferState.VerifyPending)
                            invoice.ExpirationTime = DateTime.Now.AddSeconds(command.TransactionTimeout == 0 ? _options.Ard.TransactionTimeout.TotalSeconds :
                                command.TransactionTimeout);

                        if (invoice.TransferState == (int)ArdInvoiceTransferState.ReverseSucceeded && command.TransferState == (int)ArdInvoiceTransferState.TransferVerified)
                            return await ApiResultFailed<DateTime>.Create("امکان تایید تراکنش بازگشت داده شده وجود ندارد.", 4964);

                        await _ardPaymentInvoiceRepository.Update();
                        insertDate = invoice.CreatedAt;
                    }
                    else
                    {
                        var newInvoice = new ArdPaymentInvoice
                        {
                            TransferState = command.TransferState,
                            ClientId = command.ClientId,
                            Amount = command.Amount,
                            TokenId = command.TokenId,
                            DocNumber = command.DocNumber,
                            PaymentId = command.PaymentId,
                            SecondDocNumber = command.SecondDocNumber,
                            SecondPaymentId = command.SecondPaymentId,
                            DestAccList = command.DestAccList,
                            ClientTimeStamp = command.ClientTimeStamp,
                            CreatedAt = insertDate,
                            CreatedBy = command.CreatedBy,
                            EscrowAccNo = command.EscrowAccNo,
                            SrcAccNo = command.SrcAccNo,
                            EscrowComment = command.EscrowComment,
                            SourceComment = command.SourceComment,
                            InvoiceId = command.InvoiceId,
                            RedirectAddress = command.RedirectAddress,
                            UpdatedAt = command.UpdatedAt == DateTime.MinValue ? DateTime.Now : command.UpdatedAt,
                            UpdatedBy = command.UpdatedBy,
                            Version = command.Version,
                            TokenExpDate = command.TokenExpDate,
                            ArdPaymentInvoiceItems = command.DocumentItemList?.Select(a => new ArdPaymentInvoiceItem()
                            {
                                Amount = a.Amount,
                                DestinationAccountNumber = a.DestinationAccountNumber,
                                DestinationComment = a.DestinationComment,
                                EscrowAccountNumber = a.EscrowAccountNumber,
                                EscrowComment = a.EscrowComment,
                                PaymentId = a.PaymentId,
                                CreatedAt = insertDate,
                                CreatedBy = command.CreatedBy,
                                UpdatedAt = command.CreatedAt == DateTime.MinValue ? DateTime.Now : command.CreatedAt,
                                UpdatedBy = command.UpdatedBy,
                                Version = command.Version
                            }).ToList()
                        };
                        await _ardPaymentInvoiceRepository.Add(newInvoice);
                    }

                    result = await ApiResultSuccess<DateTime>.Create(insertDate);
                }
                else
                    result = await ApiResultFailed<DateTime>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Tid- {command?.TokenId} - {ex.Message}");
                result = await ApiResultFailed<DateTime>.Create();
            }

            Logger.LogInformation($"Tid- {command?.TokenId} - AddUpInv finished. res: {result?.RsCode}");

            return result;
        }

        public async Task<ApiResult<ArdPaymentInvoiceDTO>> CancelTransaction(AddOrUpdateArdPaymentInvoiceCommand command)
        {
            Logger.LogInformation($"Tid- {command?.TokenId} - Try to CancelTransaction req: {command.ToJson()}");
            ApiResult<ArdPaymentInvoiceDTO> result = null;
            try
            {
                if (command != null)
                {
                    var invoice = await _ardPaymentInvoiceRepository.GetByTokenId(command.TokenId);
                    if (invoice == null)
                        result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);
                    else
                    {
                        var ardTransaction = await _ardPaymentInvoiceRepository.GetVerifyPendingArdTransactionByTokenId(command.TokenId);
                        if (ardTransaction == null)
                            result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create("وضعیت تراکنش معتبر نمی باشد", 1641);
                        else
                        {
                            var reverseManager = _generalReverseManager.GetArdReverseManager();
                            var doReverse = await reverseManager.DoReverseVer02(ardTransaction.RequestId, ardTransaction.TransactionId, ardTransaction.TransactionId);

                            if (doReverse.IsSuccess)
                            {
                                command.SecondDocNumber = invoice.SecondDocNumber = ((ArdReverseResult)doReverse.ReverseResult).SecondDocNumber;
                                command.TransferState = invoice.TransferState = (int)ArdInvoiceTransferState.ReverseSucceeded;
                                var invoiceUpdate = await AddUpdateInvoice(command);
                                if (invoiceUpdate.IsSuccess)
                                {
                                    var trxUpdate = await _transactionCommandServices.UpdateState(
                                         new UpdateTransactionState
                                         {
                                             State = TransactionState.Reversed,
                                             TransactionId = ardTransaction.TransactionId,
                                             ReversedObject = doReverse.ReverseResult.ToSafeJson(),
                                             TransactionKindReversed = TransactionKind.ArdPayment.ToString()
                                         });

                                    if (trxUpdate.IsSuccess)
                                    {
                                        var invoiceDto = _mapper.Map<ArdPaymentInvoiceDTO, ArdPaymentInvoice>(invoice);
                                        result = await ApiResultSuccess<ArdPaymentInvoiceDTO>.Create(invoiceDto);
                                    }
                                    else
                                        result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create(trxUpdate.Message, trxUpdate.RsCode);
                                }
                                else
                                    result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create(invoiceUpdate.Message, invoiceUpdate.RsCode);
                            }
                            else
                            {
                                if (doReverse.ReverseResult is ArdReverseResult castModel)
                                    result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create(castModel.Message);
                                else
                                    result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create("وضعیت تراکنش معتبر نمی باشد", 1641);
                            }
                        }
                    }
                }
                else
                    result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Tid- {command?.TokenId} - {ex.Message}");
                result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create();
            }

            Logger.LogInformation($"Tid- {command?.TokenId} - CancelTrx finished. res:{result?.RsCode}");

            return result;
        }
    }
}
