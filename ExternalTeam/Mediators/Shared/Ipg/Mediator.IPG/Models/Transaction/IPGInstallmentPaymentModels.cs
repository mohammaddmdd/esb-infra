using System;
using IPG.Gateway;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using System.Globalization;
using IPG.Gateway.SwitchMessages;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.IPG.Models.InputModels.InstallmentPayment;

namespace Mediator.IPG.Models.Transaction
{
    public class IPGInstallmentPaymentDetail
    {
        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }

        public long? SeqCounter { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        public string CardNumber { get; set; }

        public ModernTerminal Terminal { get; set; }

        public DateTime TransactionDate { get; set; }

        public string ClientIP { get; set; }

        public string ClientEmail { get; set; }

        public string AppName { get; set; }

        public string ClientMobileNumber { get; set; }

        public string InstallationNumber { get; set; }

        public decimal? Amount { get; set; }

        public int? DestCommandID { get; set; }

        public string Pin2 { get; set; }

        public string CVV2 { get; set; }

        public string ExpireMonth { get; set; }

        public string ExpireYear { get; set; }

        //-------------------------------------- Response

        public TransactionKind TransactionType { get; set; }

        public string UnqReferenceNumber { get; set; }

        public int Result { get; set; }

        public string Message { get; set; }

        public string DestCardHolderName { get; set; }

        public string DestCardHolderFamily { get; set; }

        public string RemainingAmount { get; set; }

        public string ShivaCode { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        //--------------------------------------

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string EncryptCardNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public static IPGInstallmentPaymentDetail Set(InputRequestInstallmentPaymentConfirmation inputRequest, InstallmentPaymentConfirmationMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            return new IPGInstallmentPaymentDetail
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                TransactionType = transactionKind,
                SwitchTerminalType = outputRequest.TerminalType,
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType(inputRequest.Terminal),
                ClientEmail = inputRequest.ClientEmail,
                AppName = inputRequest.AppName,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                Amount = inputRequest.Amount,
                CardNumber = inputRequest.CardNumber,
                ClientIP = inputRequest.ClientIP,
                DestCommandID = (int)TransactionKind.InstallmentPaymentConfirmation,
                InstallationNumber = inputRequest.InstallationNumber,
                MerchantCode = inputRequest.MerchantCode,
                SeqCounter = outputRequest.SeqCounter,
                Terminal = inputRequest.Terminal,
                TerminalCode = inputRequest.TerminalCode,
            };
        }

        public static IPGInstallmentPaymentDetail Create(InputRequestInstallmentPayment inputRequest, InstallmentPaymentMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            return new IPGInstallmentPaymentDetail
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                TransactionType = transactionKind,
                SwitchTerminalType = outputRequest.TerminalType,
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType(inputRequest.Terminal),
                ClientEmail = inputRequest.ClientEmail,
                AppName = inputRequest.AppName,
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                Amount = inputRequest.Amount,
                CardNumber = inputRequest.CardNumber,
                ClientIP = inputRequest.ClientIP,
                DestCommandID = (int)TransactionKind.IPGInstallmentPayment,
                InstallationNumber = inputRequest.InstallationNumber,
                MerchantCode = inputRequest.MerchantCode,
                SeqCounter = outputRequest.SeqCounter,
                Terminal = inputRequest.Terminal,
                TerminalCode = inputRequest.TerminalCode,
                Pin2 = inputRequest.Pin2,
                CVV2 = inputRequest.Cvv2,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear
            };
        }
    }
}
