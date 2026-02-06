using Fanap.IPG.Common;
using IPG.Gateway;
using IPG.Gateway.SwitchMessages;
using Mediator.IPG.Helper;
using Mediator.IPG.Models.InputModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Mediator.IPG.Models.Transaction
{
    public class IPGCardInfoDetail
    {
        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public TransactionKind TransactionType { get; set; }

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string Email { get; set; }

        public string AppName { get; set; }

        public string EncryptDestinationPAN { get; set; }

        public string MaskDestinationPAN { get; set; }

        public string HashDestinationPAN { get; set; }

        public string PhoneNumber { get; set; }

        public string UserAgent { get; set; }

        public string DeviceId { get; set; }

        public string Platform { get; set; }

        public string ClientIp { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public static IPGCardInfoDetail Set(InputRequestGetCardInfo inputRequest, CardInformationMessage outputRequest, ILogger logger, TransactionKind transactionKind, string TDESKey)
        {
            return new IPGCardInfoDetail
            {
                TransactionId = outputRequest.TransactionId,
                ReferenceNumber = outputRequest.ReferenceNumber,
                TransactionDate = Convert.ToDateTime(outputRequest.TransactionDate, DateTimeFormatInfo.InvariantInfo),
                TransactionType = transactionKind,
                SwitchTerminalType = outputRequest.TerminalType,
                SwitchOriginalTerminalType = Utility.GetOriginalTerminalType(inputRequest.Terminal),
                Email = inputRequest.ClientEmail,
                AppName = inputRequest.AppName,
                EncryptDestinationPAN = Cryptography.EncryptTDES(inputRequest.DestinationCardNumber, TDESKey),
                MaskDestinationPAN = CommonHelpers.MaskCardNumber(inputRequest.DestinationCardNumber),
                HashDestinationPAN = CommonHelpers.HashSha256(inputRequest.DestinationCardNumber, logger),
                PhoneNumber = inputRequest.ClientMobileNumber,
                UserAgent = inputRequest.ClientUserAgent,
                DeviceId = inputRequest.ClientDeviceId,
                Platform = inputRequest.ClientPlatform,
                ClientIp = inputRequest.ClientIP
            };
        }
    }
}