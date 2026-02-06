using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

namespace IPG.Gateway.SwitchMessages
{
    public class ChangePinMessage:FinancialMessage
    {
        private string _pinType;
        private string _oldPin;
        private string _newPin;

        public ChangePinMessage()
        {
            Code = MessageCode.ChangePin;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }
        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
                _seqCounter = GetNextSeqNumber();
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
            result += "     <pinType>" + _pinType + "000</pinType>";
            result += "     <oldPin>" + _oldPin + "000</oldPin>";
            result += "     <newPin>" + _newPin + "000</newPin>";
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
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
            ChangePinReverse result = new ChangePinReverse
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

        public string PinType
        {
            get { return _pinType; }
            set { _pinType = value; }
        }
        public string OldPin
        {
            get { return _oldPin; }
            set { _oldPin = value; }
        }
        public string NewPin
        {
            get { return _newPin; }
            set { _newPin = value; }
        }
        public override string ToString()
        {
            return ToXML();
        }

        
    }
}
