using System;
using System.Text;
using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class ThirdPartyPaymentReverse:ReverseMessage
    {
        public ThirdPartyPaymentReverse(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.ThirdPartyPaymentReverse;
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
               // _seqCounter = CacheManagerSeqCounter.Next();//GetNextSeqNumber();//Redis Change
            }
            var result = new StringBuilder();
            result.Append("<?xml version=\"1.0\"?>");
            result.Append("<command>");
            result.Append("     <commandID>" + _code + "</commandID>");
            result.Append("     <referenceNumber>" + _referenceNumber + "</referenceNumber>");
            result.Append("     <seqCounter>" + _seqCounter + "</seqCounter>");
            result.Append("     <cardNumber>" + _cardNumber + "</cardNumber>");
            result.Append("     <merchantCode>" + _merchantCode + "</merchantCode>");
            result.Append("     <terminalCode>" + _terminalCode + "</terminalCode>");
            result.Append("     <originalTransactionDate>" + _omTransactionDate + "</originalTransactionDate>");
            result.Append("     <originalReferenceNumber>" + _omReferenceNumber + "</originalReferenceNumber>");
            result.Append("     <originalSeqCounter>" + _omSeqCounter + "</originalSeqCounter>");
            result.Append("     <transactionDate>" + _transactionDate + "</transactionDate>");
            result.Append("     <terminalType>" + TerminalType + "</terminalType>");
            result.Append("     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>");

            if (dispatcherMessage.ApiOptions[SettingConst.SendDestCommandIDToSW].ToSafeBool() && _destCommandID.ToSafeInt() != 0)                
                    result.Append("     <destCommandID>" + _destCommandID + "</destCommandID>");

            result.Append("</command>");

            return result.ToString();
        }
        
        public override string ToISO(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
