using System;
using IPG.Gateway;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using System.Globalization;
using IPG.Gateway.SwitchMessages;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.IPG.Models.Transaction
{
    public class IPGGetAccountInformationDetail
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

        public string DestinationAccountNumber { get; set; }

        public string ClientMobileNumber { get; set; }

        public int? DestCommandID { get; set; }

        //-------------------------------------- Response

        public TransactionKind TransactionType { get; set; }

        public string UnqReferenceNumber { get; set; }

        public int Result { get; set; }

        public string Message { get; set; }

        public string ShivaCode { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        //--------------------------------------

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string EncryptCardNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public static IPGGetAccountInformationDetail Set(InputRequestGetAccountInformation inputRequest, AccountInformationMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            return new IPGGetAccountInformationDetail
            {
                AppName = inputRequest.AppName,
                ClientIP = inputRequest.ClientIP,
                Terminal = inputRequest.Terminal,
                TransactionType = transactionKind,
                CardNumber = inputRequest.CardNumber,
                SeqCounter = outputRequest.SeqCounter,
                ClientEmail = inputRequest.ClientEmail,
                TerminalCode = inputRequest.TerminalCode,
                MerchantCode = inputRequest.MerchantCode,
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                ClientMobileNumber = inputRequest.ClientMobileNumber,
                DestCommandID = (int)TransactionKind.AccountInformation,
                DestinationAccountNumber = inputRequest.DestinationAccountNumber,
                MaskedCardNumber = CommonHelpers.MaskCardNumber(inputRequest.CardNumber),
                HashedCardNumber = CommonHelpers.HashSha256(inputRequest.CardNumber, logger),
                EncryptCardNumber = Cryptography.EncryptTDES(inputRequest.CardNumber, TDESKey),
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
            };
        }
    }
}
