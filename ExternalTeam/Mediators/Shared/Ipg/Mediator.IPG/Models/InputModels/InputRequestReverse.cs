using System;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using System.Collections.Generic;
using Mediator.IPG.Models.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestReverse : IRequestBody
    {
        public bool FromJob { get; set; }

        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public long? SeqCounter { get; set; }

        public string CardNumber { get; set; }

        public string TerminalCode { get; set; }

        public string MerchantCode { get; set; }

        public ModernTerminal? ModernTerminalType { get; set; }

        public int? DestCommandID { get; set; }

        public TransactionKind? TransKind { get; set; }

        public string AppName { get; set; }

        public decimal? Amount { get; set; }

        public string ClientEmail { get; set; }

        public string ClientMobileNumber { get; set; }

        public string ClientIP { get; set; }

        public string InstallationNumber { get; set; }

        public void Validate(bool SendDestCommandIDToSW)
        {
            if (!string.IsNullOrEmpty(TransactionId))
                return;
            var errorList = new List<ErrorItem>();

            if (ReferenceNumber is null)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(ReferenceNumber), ReferenceNumber));

            if (TransactionDate is null)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(TransactionDate), TransactionDate));

            if (SeqCounter is null)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(SeqCounter), SeqCounter));

            if (string.IsNullOrEmpty(CardNumber))
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(CardNumber), CardNumber));

            if (TerminalCode is null)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(TerminalCode), TerminalCode));

            if (MerchantCode is null)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(MerchantCode), MerchantCode));

            if (ModernTerminalType is null)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(ModernTerminalType), ModernTerminalType));

            if (TransKind is null)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.RequiredParameterIsNotEntered, nameof(TransKind), TransKind));

            if (SendDestCommandIDToSW && DestCommandID.ToSafeInt() != 0 && DestCommandID.ToSafeInt() >= 2000)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.SignSentParameterIsWrong, nameof(DestCommandID), DestCommandID));

            throw new MediatorException("CheckInput", (int)RsCodeType.WrongInputParameters, errorList);
        }
        
    }
}
