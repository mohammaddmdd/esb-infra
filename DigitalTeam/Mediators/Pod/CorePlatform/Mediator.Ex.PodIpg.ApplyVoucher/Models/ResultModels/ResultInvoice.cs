using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using System;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.ApplyVoucher.Helpers;
using Microsoft.Extensions.Logging;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultInvoice
    {
        public long? Id { get; set; }

        public decimal? TotalAmountWithoutDiscount { get; set; }

        public decimal? DelegationAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? PayableAmount { get; set; }

        public decimal? Vat { get; set; }

        public string IssuanceDate { get; set; }

        public string DeliveryDate { get; set; }

        public string BillNumber { get; set; }

        public string IssuancePersianDate { get; set; }

        public string PaymentBillNumber { get; set; }

        public ResultBankGateway BankGateway { get; set; }

        public string TransactionReferenceId { get; set; }

        public string UniqueNumber { get; set; }

        public long? TrackerId { get; set; }

        public long? TerminalNumber { get; set; }

        public string Description { get; set; }

        public string PaymentDate { get; set; }

        public bool? Payed { get; set; }

        public long? Serial { get; set; }

        public bool? Canceled { get; set; }

        public string CancelDate { get; set; }

        public long? WillCancelAfterTimeout { get; set; }

        public long? CancelTimeoutInSeconds { get; set; }

        public ResultBusiness Business { get; set; }

        public List<ResultInvoiceItem> InvoiceItem { get; set; }

        public ResultGuild Guild { get; set; }

        public ResultAddress Address { get; set; }

        public ResultUser User { get; set; }

        public string PhoneNumber { get; set; }

        public string CellphoneNumber { get; set; }

        public bool? Closed { get; set; }

        public bool? VerificationNeeded { get; set; }

        public string VerificationDate { get; set; }

        public long? EditedInvoiceId { get; set; }

        public string Wallet { get; set; }

        public string Metadata { get; set; }

        public Object CustomerInvoice { get; set; }

        public List<Object> SubInvoices { get; set; }

        public bool? Safe { get; set; }

        public bool? PostVoucherEnabled { get; set; }

        public string ReferenceNumber { get; set; }

        public string LastFourDigitOfCardNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public ResultUser Issuer { get; set; }

        public bool? WillBeBlocked { get; set; }

        public long? WillBlockedFor { get; set; }

        public bool? WillBePaid { get; set; }

        public long? WillBePaidAt { get; set; }

        public string PaymentToolCode { get; set; }

        public bool? BillSettled { get; set; }

        public string Rrn { get; set; }

        public long? UnsafeCloseTimeOut { get; set; }

        public bool? Withdrawable { get; set; }

        public string ShaparakTransactionDate { get; set; }

        public ResultUser Payer { get; set; }

        public string DepositId { get; set; }

        public string DepositBillId { get; set; }

        public ResultUser Caller { get; set; }

        public ResultCmsTerminal ShaparakTerminal { get; set; }

        public bool? Edited { get; set; }

        public bool? Waiting { get; set; }

        public bool? SubInvoice { get; set; }

        public static ResultInvoice Create(ResponseInvoice data, ILogger logger)
        {
            if (data == null)
                return null;
            return new ResultInvoice()
            {
                Id = data.Id,
                CancelDate = data.CancelDate.ToSafeStringDateTimeWithoutDefault(logger),
                CancelTimeoutInSeconds = data.CancelTimeoutInSeconds,
                Canceled = data.Canceled,
                DelegationAmount = data.DelegationAmount,
                DeliveryDate = data.DeliveryDate.ToSafeStringDateTimeWithoutDefault(logger),
                DepositBillId = data.DepositBillId,
                Edited = data.Edited,
                Waiting = data.Waiting,
                DepositId = data.DepositId,
                IssuanceDate = data.IssuanceDate.ToSafeStringDateTimeWithoutDefault(logger),
                PayableAmount = data.PayableAmount,
                Payed = data.Payed,
                PaymentBillNumber = data.PaymentBillNumber,
                Closed = data.Closed,
                PaymentDate = data.PaymentDate.ToSafeStringDateTimeWithoutDefault(logger),
                PostVoucherEnabled = data.PostVoucherEnabled,
                ReferenceNumber = data.ReferenceNumber,
                Safe = data.Safe,
                Serial = data.Serial,
                ShaparakTransactionDate = data.ShaparakTransactionDate.ToSafeStringDateTimeWithoutDefault(logger),
                SubInvoice = data.SubInvoice,
                TotalAmount = data.TotalAmount,
                TotalAmountWithoutDiscount = data.TotalAmountWithoutDiscount,
                UniqueNumber = data.UniqueNumber,
                UnsafeCloseTimeOut = data.UnsafeCloseTimeOut,
                Vat = data.Vat,
                VerificationNeeded = data.VerificationNeeded,
                WillBeBlocked = data.WillBeBlocked,
                WillBePaid = data.WillBePaid,
                Withdrawable = data.Withdrawable,
                WillCancelAfterTimeout = data.WillCancelAfterTimeout,
                Business = ResultBusiness.Create(data.Business),
                Caller = ResultUser.Create(data.Caller),
                Guild = ResultGuild.Create(data.Guild),
                InvoiceItem = ResultInvoiceItem.Create(data.InvoiceItem, logger),
                Issuer = ResultUser.Create(data.Issuer),
                WillBePaidAt = data.WillBePaidAt,
                IssuancePersianDate = data.IssuancePersianDate,
                BankGateway = ResultBankGateway.Create(data.BankGateway),
                Rrn = data.Rrn,
                PhoneNumber = data.PhoneNumber,
                PaymentToolCode = data.PaymentToolCode,
                Address = ResultAddress.Create(data.Address),
                BillNumber = data.BillNumber,
                BillSettled = data.BillSettled,
                CellphoneNumber = data.CellphoneNumber,
                Description = data.Description,
                EditedInvoiceId = data.EditedInvoiceId,
                LastFourDigitOfCardNumber = data.LastFourDigitOfCardNumber,
                MaskedCardNumber = data.MaskedCardNumber,
                Metadata = data.Metadata,
                Payer = ResultUser.Create(data.Payer),
                ShaparakTerminal = ResultCmsTerminal.Create(data.ShaparakTerminal, logger),
                TerminalNumber = data.TerminalNumber,
                TrackerId = data.TrackerId,
                TransactionReferenceId = data.TransactionReferenceId,
                User = ResultUser.Create(data.User),
                VerificationDate = data.VerificationDate.ToSafeStringDateTimeWithoutDefault(logger),
                Wallet = data.Wallet,
                WillBlockedFor = data.WillBlockedFor,
                CustomerInvoice = null,
                SubInvoices = null

            };
        }
    }
}
