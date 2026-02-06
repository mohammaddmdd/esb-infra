using System;
using System.Text;
using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentPaymentReverse : ReverseMessage
    {
        public InstallmentPaymentReverse(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.InstallmentReverse;
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToISO(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
                //_seqCounter = CacheManagerSeqCounter.Next();//GetNextSeqNumber();//Redis Change
            }
            var result = new StringBuilder();
            result.Append("<?xml version=\"1.0\"?>");
            result.Append("<command>");
            result.Append("     <commandID>" + _code + "</commandID>");
            result.Append("     <referenceNumber>" + _referenceNumber + "</referenceNumber>");
            result.Append("     <seqCounter>" + _seqCounter + "</seqCounter>");
            result.Append("     <merchantCode>" + _merchantCode + "</merchantCode>");
            result.Append("     <terminalCode>" + _terminalCode + "</terminalCode>");
            result.Append("     <cardNumber>" + _cardNumber + "</cardNumber>");
            result.Append("     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>");
            result.Append("     <originalTransactionDate>" + _omTransactionDate + "</originalTransactionDate>");
            result.Append("     <originalReferenceNumber>" + _omReferenceNumber + "</originalReferenceNumber>");
            result.Append("     <originalSeqCounter>" + _omSeqCounter + "</originalSeqCounter>");
            result.Append("     <transactionDate>" + _transactionDate + "</transactionDate>");
            result.Append("     <terminalType>" + TerminalType + "</terminalType>");
            result.Append("     <appName>" + AppName + "</appName>");
            result.Append("</command>");

            return result.ToString();
        }
        public override string ToString()
        {
            return ToXML();
        }
    }
}