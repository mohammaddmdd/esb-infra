
using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class Pin1ChangeWithPhysicalCardMessage : FinancialMessage
    {
        private string _newPin;
        

        public Pin1ChangeWithPhysicalCardMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.Pin1ChangeWithPhysicalCard;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = true;
        }
        public override string ToXML(bool isForSend)
        {
            string result = "";

            if (!string.IsNullOrEmpty(_track2) && !string.IsNullOrEmpty(PinBlock))
            {
                result += "     <pin1>" + _pinBlock + "</pin1>";
                result += "     <trk2>" + _track2 + "</trk2>";
            }
            else
            {
                result += GetCardXMLTags();
            }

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
