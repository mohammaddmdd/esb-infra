using System;
using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class TransferToAccountReverse:ReverseMessage
    {
        public TransferToAccountReverse(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code=MessageCode.TransferToAccountReverse;
        }

        public TransferToAccountReverse(MessageCode code, DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = code; 
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
                //_seqCounter = CacheManagerSeqCounter.Next();//GetNextSeqNumber();//Redis Change
            }
            string result = "";
            result += "<?xml version=\"1.0\"?>";
            result += "<command>";
            result += "     <commandID>" + _code + "</commandID>";
            result += "     <referenceNumber>" + _referenceNumber + "</referenceNumber>";
            result += "     <seqCounter>" + _seqCounter + "</seqCounter>";
            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <merchantCode>" + _merchantCode + "</merchantCode>";
            result += "     <terminalCode>" + _terminalCode + "</terminalCode>";
            result += "     <originalTransactionDate>" + _omTransactionDate + "</originalTransactionDate>";
            result += "     <originalReferenceNumber>" + _omReferenceNumber + "</originalReferenceNumber>";
            result += "     <originalSeqCounter>" + _omSeqCounter + "</originalSeqCounter>";
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
            result += "     <terminalType>" + TerminalType + "</terminalType>";
            result += "     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>";
            result += "</command>";

            return result;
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
