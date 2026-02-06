using System;
using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class RefundMessage : FinancialMessage
    {
        private string _invoiceNumber;
        private string _invoiceDate;
        private long _amount;
        protected string _omTransactionDate;
        protected int _omReferenceNumber;
        protected int _omSeqCounter;
        private string _irPrRecord;
        private string _unqReferenceNumber;

        public RefundMessage(string originalRM,DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.Refund;
            _referenceNumber = originalRM;
        }

        public override string ToXML(bool isForSend)
        {
            string result = "";

            result += GetCardXMLTags();

            result += "     <invoiceNumber>" + _invoiceNumber + "</invoiceNumber>";
            result += "     <invoiceDate>" + _invoiceDate + "</invoiceDate>";
            result += "     <amount>" + _amount + "</amount>";
            result += "     <originalTransactionDate>" + _omTransactionDate + "</originalTransactionDate>";
            result += "     <originalReferenceNumber>" + _omReferenceNumber + "</originalReferenceNumber>";
            result += "     <originalSeqCounter>" + _omSeqCounter + "</originalSeqCounter>";
            if (!string.IsNullOrEmpty(_irPrRecord))
                result += "     <irPrRecord>" + _irPrRecord + "</irPrRecord>";
            result += "     <unqReferenceNumber>" + _unqReferenceNumber + "</unqReferenceNumber>";

            return ToXMLBase(isForSend, result);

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

        public override ReverseMessage ToReverseMSG()
        {
            RefundReverse result = new RefundReverse(dispatcherMessage, logger)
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

        public string InvoiceNumber
        {
            get { return _invoiceNumber; }
            set { _invoiceNumber = value; }
        }

        public string InvoiceDate
        {
            get { return _invoiceDate; }
            set { _invoiceDate = value; }
        }

        public long Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }

        public string OMTransactionDate
        {
            get { return _omTransactionDate; }
            set { _omTransactionDate = value; }
        }

        public int OMReferenceNumber
        {
            get { return _omReferenceNumber; }
            set { _omReferenceNumber = value; }
        }

        public int OMSeqCounter
        {
            get { return _omSeqCounter; }
            set { _omSeqCounter = value; }
        }

        public string IrPrRecord
        {
            get { return _irPrRecord; }
            set { _irPrRecord = value; }
        }

        public string UnqReferenceNumber
        {
            get { return _unqReferenceNumber; }
            set { _unqReferenceNumber = value; }
        }        
    }
}
