using System;
using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public abstract class ReverseMessage : RequestMessage
    {
        protected string _omTransactionDate;
        protected string _omReferenceNumber;
        protected long _omSeqCounter;        

        public ReverseMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            _merchantCode = _myMerchantID;
            _terminalCode = _myTerminalID;
        }

        public new string ReferenceNumber
        {
            get { return _referenceNumber; }
            set { _referenceNumber = value; }
        }

        public string OMTransactionDate
        {
            get { return _omTransactionDate; }
            set { _omTransactionDate = value; }
        }

        public string OMReferenceNumber
        {
            get { return _omReferenceNumber; }
            set { _omReferenceNumber = value;  }
        }

        public long OMSeqCounter
        {
            get { return _omSeqCounter; }
            set { _omSeqCounter = value; }
        }

        public new string AppName
        {
            get { return _appName; }
            set { _appName = value; }
        }

        public new string ToXML()
        {
            return ToCorrectString(a => ToXML(false));
        }

        public new string ToISO()
        {
            return ToCorrectString(a => ToISO(false));
        }

        public new string ToIFX()
        {
            return ToCorrectString(a => ToISO(false));
        }

        private string ToCorrectString(Func<bool, string> baseMethod)
        {
            string track2Temp = "";

            if (!string.IsNullOrEmpty(_track2))
            {
                track2Temp = _track2;
                _track2 = "??????";
            }

            string cardNumberTemp = _cardNumber;
            _cardNumber = _cardNumber.ToCardNumDisplayFormat();

            string result = baseMethod(false);

            _cardNumber = cardNumberTemp;
            if (!string.IsNullOrEmpty(_track2))
            {
                _track2 = track2Temp;
            }
            _cardNumber = cardNumberTemp;

            return result;
        }
    }
}
