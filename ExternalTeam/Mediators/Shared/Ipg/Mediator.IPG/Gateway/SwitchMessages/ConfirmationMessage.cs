using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class ConfirmationMessage : FinancialMessage
    {
        private string _origTransactionDate;
        private long _origReferenceNumber;
        private int _origSeqCounter;

        public ConfirmationMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.Confirmation;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public string OrigTransactionDate
        {
            get { return _origTransactionDate; }
            set { _origTransactionDate = value; }
        }

        public long OrigReferenceNumber
        {
            get { return _origReferenceNumber; }
            set { _origReferenceNumber = value; }
        }

        public int OrigSeqCounter
        {
            get { return _origSeqCounter; }
            set { _origSeqCounter = value; }
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
               // _seqCounter = CacheManagerSeqCounter.Next();//GetNextSeqNumber();//Redis Change
            }

            var result = "";
            result += "<?xml version=\"1.0\"?>";
            result += "<command>";
            result += "     <commandID>" + _code + "</commandID>";
            result += "     <referenceNumber>" + _referenceNumber + "</referenceNumber>";
            result += "     <seqCounter>" + _seqCounter + "</seqCounter>";
            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <merchantCode>" + _merchantCode + "</merchantCode>";
            result += "     <terminalCode>" + _terminalCode + "</terminalCode>";
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
            result += "     <originalTransactionDate>" + _origTransactionDate + "</originalTransactionDate>";
            result += "     <originalReferenceNumber>" + _origReferenceNumber + "</originalReferenceNumber>";
            result += "     <originalSeqCounter>" + _origSeqCounter + "</originalSeqCounter>";
            result += "     <terminalType>" + TerminalType + "</terminalType>";
            result += "     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>";
            result += "</command>";

            base.RefineXML(ref result);
            return result;
        }

        public override string ToISO(bool isForSend)
        {
            throw new System.NotImplementedException();
        }

        public override string ToIFX(bool isForSend)
        {
            throw new System.NotImplementedException();
        }

        public override ReverseMessage ToReverseMSG()
        {
            ConfirmationReverse result = new ConfirmationReverse(dispatcherMessage, logger)
            {
                                             ReferenceNumber = ReferenceNumber,
                                             OMTransactionDate = TransactionDate,
                                             OMReferenceNumber = ReferenceNumber,
                                             OMSeqCounter = SeqCounter,
                                             CardNumber = CardNumber,
                                             TerminalCode = TerminalCode,
                                             MerchantCode = MerchantCode,
                                             ModernTerminalType = ModernTerminalType
                                         };
            return result;
        }

        public override string ToString()
        {
            return ToXML();
        }
        
        
    }
}
