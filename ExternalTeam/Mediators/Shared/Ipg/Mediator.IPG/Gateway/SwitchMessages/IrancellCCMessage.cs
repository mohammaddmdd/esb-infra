using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using IPG.CommonLibrary;
namespace IPG.Gateway.SwitchMessages
{
    public class IrancellCCMessage : FinancialMessage
    {
        private int _chargeCardAmount;

        public IrancellCCMessage()
        {
          //  Code = MessageCode.IrancellCC;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
                //_seqCounter = GetNextSeqNumber();
            }
            string result = "";
            result += "<?xml version=\"1.0\"?>";
            result += "<command>";
            result += "     <commandID>" + _code + "</commandID>";
            result += "     <referenceNumber>" + _referenceNumber + "</referenceNumber>";
            result += "     <seqCounter>" + _seqCounter + "</seqCounter>";
            result += "     <merchantCode>" + _merchantCode + "</merchantCode>";
            result += "     <terminalCode>" + _terminalCode + "</terminalCode>";
            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <pin2>" + _pin2 + "</pin2>";
            result += "     <cvv2>" + _cvv2 + "</cvv2>";
            result += "     <expireYear>" + _expireYear + "</expireYear>";
            result += "     <expireMonth>" + _expireMonth + "</expireMonth>";
            result += "     <amount>" + _chargeCardAmount + "</amount>";
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
            result += "     <IP>" + _ip + "</IP>";
            result += "     <eMail>" + _email + "</eMail>";
            result += "</command>";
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
            IrancellCCReverse result = new IrancellCCReverse
                                           {
                                               ReferenceNumber = ReferenceNumber,
                                               OMTransactionDate = TransactionDate,
                                               OMReferenceNumber = ReferenceNumber,
                                               OMSeqCounter = SeqCounter,
                                               CardNumber = CardNumber,
                                               TerminalCode = TerminalCode,
                                               MerchantCode = MerchantCode
                                           };
            return result;
        }

        public IrancellChargeCard ChargeCardAmount
        {
            get { return (IrancellChargeCard)_chargeCardAmount; }
            set { _chargeCardAmount = (int)value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
