using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Helpers;
using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Shared.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResultModels
{
    public class ResultPayAnyInvoiceByLoan
    {
        public long? Id { get; set; }

        public decimal? TotalAmountWithoutDiscount { get; set; }

        public decimal? DelegationAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? PayableAmount { get; set; }

        public decimal? Vat { get; set; }

        public decimal? ClearAmount { get; set; }

        public string IssuanceDate { get; set; }

        public string DeliveryDate { get; set; }

        public string PaymentBillNumber { get; set; }

        public string UniqueNumber { get; set; }

        public string PaymentDate { get; set; }

        public bool? Payed { get; set; }

        public long? Serial { get; set; }

        public bool? Canceled { get; set; }

        public string CancelDate { get; set; }

        public long? WillCancelAfterTimeout { get; set; }

        public long? CancelTimeoutInSeconds { get; set; }

        public ResultBusiness Business { get; set; }

        public ResultGuildSrv Guild { get; set; }

        public ResultUserSrv User { get; set; }

        public string CellphoneNumber { get; set; }

        public bool? Closed { get; set; }

        public bool? VerificationNeeded { get; set; }

        public string Wallet { get; set; }

        public bool? Safe { get; set; }

        public bool? PostVoucherEnabled { get; set; }

        public string ReferenceNumber { get; set; }

        public bool? WillBeBlocked { get; set; }

        public bool? WillBePaid { get; set; }

        public long? UnsafeCloseTimeOut { get; set; }

        public string PaymentToolCode { get; set; }

        public bool? Withdrawable { get; set; }

        public string ShaparakTransactionDate { get; set; }

        public ResultPayer Payer { get; set; }

        public string DepositId { get; set; }

        public string DepositBillId { get; set; }

        public ResultCaller Caller { get; set; }

        public string IssuanceDocumentDate { get; set; }

        public string CloseDate { get; set; }

        public bool? CanPayByClearing { get; set; }

        public bool? Edited { get; set; }

        public bool? Waiting { get; set; }

        public bool? SubInvoice { get; set; }

        public static ResultPayAnyInvoiceByLoan Create(ResponsePayAnyInvoiceByLoan data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultPayAnyInvoiceByLoan()
            {
                Id = data.Id,
                TotalAmountWithoutDiscount = data.TotalAmountWithoutDiscount,
                DelegationAmount = data.DelegationAmount,
                TotalAmount = data.TotalAmount,
                PayableAmount = data.PayableAmount,
                Vat = data.Vat,
                ClearAmount = data.ClearAmount,
                IssuanceDate = data.IssuanceDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                DeliveryDate = data.DeliveryDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                PaymentBillNumber = data.PaymentBillNumber,
                UniqueNumber = data.UniqueNumber,
                PaymentDate = data.PaymentDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Payed = data.Payed,
                Serial = data.Serial,
                Canceled = data.Canceled,
                CancelDate = data.CancelDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                WillCancelAfterTimeout = data.WillCancelAfterTimeout,
                CancelTimeoutInSeconds = data.CancelTimeoutInSeconds,
                Business = ResultBusiness.Create(data.Business),
                Guild = ResultGuildSrv.Create(data.GuildSrv),
                User = ResultUserSrv.Create(data.UserSrv),
                CellphoneNumber = data.CellphoneNumber,
                Closed = data.Closed,
                VerificationNeeded = data.VerificationNeeded,
                Wallet = data.Wallet,
                Safe = data.Safe,
                PostVoucherEnabled = data.PostVoucherEnabled,
                ReferenceNumber = data.ReferenceNumber,
                WillBeBlocked = data.WillBeBlocked,
                WillBePaid = data.WillBePaid,
                UnsafeCloseTimeOut = data.UnsafeCloseTimeOut,
                PaymentToolCode = data.PaymentToolCode,
                Withdrawable = data.Withdrawable,
                ShaparakTransactionDate = data.ShaparakTransactionDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Payer = ResultPayer.Create(data.Payer),
                DepositBillId = data.DepositBillId,
                DepositId = data.DepositId,
                Caller = ResultCaller.Create(data.Caller),
                IssuanceDocumentDate = data.IssuanceDocumentDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                CloseDate = data.CloseDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                CanPayByClearing = data.CanPayByClearing,
                Edited = data.Edited,
                Waiting = data.Waiting,
                SubInvoice = data.SubInvoice
            };
        }
    }
}
