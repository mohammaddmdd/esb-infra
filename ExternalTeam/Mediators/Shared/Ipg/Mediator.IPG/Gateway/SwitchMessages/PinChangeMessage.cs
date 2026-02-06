using Fanap.IPG.Common;
using IPG.CommonLibrary;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class PINChangeMessage : FinancialMessage
    {
        private int _pinType;
        private string _oldPin;
        private string _newPin;

        public PINChangeMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.ChangePin;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public override string ToXML(bool isForSend)
        {
            string result = "";

            result += GetCardXMLTags();

            result += "     <pinType>" + _pinType + "</pinType>";
            result += "     <oldPin>" + _oldPin + "</oldPin>";
            result += "     <newPin>" + _newPin + "</newPin>";

            return ToXMLBase(isForSend, result);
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
            PINChangeReverse result = new PINChangeReverse(dispatcherMessage, logger)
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

        public PinType PinType
        {
            get { return (PinType)_pinType; }
            set { _pinType = (int)value; }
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
