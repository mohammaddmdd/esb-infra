using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace IPG.Gateway.SwitchMessages
{
    public class EPaymentMessage : FinancialMessage
    {
        private string _invoiceNumber;
        private string _invoiceDate;
        private long _amount;
        private long _invoiceUID;
        private string _irPrRecord;
        private string _multiPaymentData;
        private string _docDescription;
        private string _PIDN;
        private int _company;

        public EPaymentMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.EPayment;
        }

        public override string ToXML(bool isForSend)
        {
            var result = new StringBuilder();

            result.Append(GetCardXMLTags());
            result.Append("     <invoiceNumber>" + _invoiceNumber + "</invoiceNumber>");
            result.Append("     <invoiceDate>" + _invoiceDate + "</invoiceDate>");
            result.Append("     <amount>" + _amount + "</amount>");

            if (dispatcherMessage.ApiOptions[SettingConst.SendingInvoiceUIDToSwitch].ToSafeBool())
                result.Append("     <invoiceUID>" + _invoiceUID + "</invoiceUID>");

            if (!string.IsNullOrEmpty(_irPrRecord))
                result.Append("     <irPrRecord>" + _irPrRecord + "</irPrRecord>");

            if (dispatcherMessage.ApiOptions[SettingConst.HasMultiPaymentDataTagToSW].ToSafeBool() && !string.IsNullOrEmpty(_multiPaymentData))
                result.Append("     <multiPaymentData>" + _multiPaymentData + "</multiPaymentData>");

            if (dispatcherMessage.ApiOptions[SettingConst.HasDocDescription].ToSafeBool() && !string.IsNullOrEmpty(_docDescription))
                result.Append("     <docDesc>" + _docDescription + "</docDesc>");

            if (dispatcherMessage.ApiOptions[SettingConst.HasPIDN].ToSafeBool() && !string.IsNullOrEmpty(_PIDN))
            {
                result.Append("     <purchaseIdentificationNumber>" + _PIDN + "</purchaseIdentificationNumber>");
                result.Append("     <company>" + dispatcherMessage.ApiOptions[SettingConst.MerchantCustomCompany] + "</company>");
            }

            bool wasSetManually = !string.IsNullOrEmpty(TransactionDate) && SeqCounter != 0;
            return ToXMLBase(isForSend, result.ToString(), wasSetManually);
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
            EPaymentReverse result = new EPaymentReverse(dispatcherMessage, logger)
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
        public long InvoiceUID
        {
            get { return _invoiceUID; }
            set { _invoiceUID = value; }
        }
        public string IrPrRecord
        {
            get { return _irPrRecord; }
            set { _irPrRecord = value; }
        }
        public string MultiPaymentData
        {
            get { return _multiPaymentData; }
            set { _multiPaymentData = value; }
        }
        public string DocDescription
        {
            get { return _docDescription; }
            set { _docDescription = value; }
        }

        public string PIDN
        {
            get { return _PIDN; }
            set { _PIDN = value; }
        }

        public int Company
        {
            get { return _company; }
            set { _company = value; }
        }

        //public string ToShortFormStr()
        //{

        //    string result = "";

        //    if (Settings.SendingInvoiceUIDToSwitch)
        //    {
        //        result += "     <invoiceUID>" + _invoiceUID + "</invoiceUID>";
        //    }

        //    if (!string.IsNullOrEmpty(_irPrRecord))
        //        result += "     <irPrRecord>" + _irPrRecord + "</irPrRecord>";
        //    if (Settings.HasMultiPaymentDataTagToSW)
        //    {
        //        if (!string.IsNullOrEmpty(_multiPaymentData))
        //            result += "     <multiPaymentData>" + _multiPaymentData + "</multiPaymentData>";
        //    }
        //    if (Settings.HasDocDescription)
        //    {
        //        if (!string.IsNullOrEmpty(_DocDescription))
        //            result += "     <docDesc>" + _DocDescription + "</docDesc>";
        //    }

        //    return base.ToShortFormString(result);

        //}
    }
}
