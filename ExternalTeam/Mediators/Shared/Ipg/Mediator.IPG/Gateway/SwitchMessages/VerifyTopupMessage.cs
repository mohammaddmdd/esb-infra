using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace IPG.Gateway.SwitchMessages
{
    public class VerifyTopupMessage : FinancialMessage
    {
        private int _chargeType;
        private string _verifyIndex;
        private string _phoneNumber;
        private decimal _payAmount;

        public VerifyTopupMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.VerifyTopup;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public override string ToXML(bool isForSend)
        {
            var result = new StringBuilder();
            result.Append(GetCardXMLTags());
            result.Append("     <chargeType>" + _chargeType + "</chargeType>");
            result.Append("     <verifyIndex>" + _verifyIndex + "</verifyIndex>");
            result.Append("     <phoneNumber>" + _phoneNumber + "</phoneNumber>");
            result.Append("     <payAmount>" + _payAmount + "</payAmount>");

            if (dispatcherMessage.ApiOptions[SettingConst.SendDestCommandIDToSW].ToSafeBool() && _destCommandID.ToSafeInt() != 0)
                result.Append("     <destCommandID>" + _destCommandID + "</destCommandID>");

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
            VerifyTopupReverse result = new VerifyTopupReverse(dispatcherMessage, logger)
            {
                ReferenceNumber = ReferenceNumber,
                OMTransactionDate = TransactionDate,
                OMReferenceNumber = ReferenceNumber,
                OMSeqCounter = SeqCounter,
                CardNumber = CardNumber,
                TerminalCode = TerminalCode,
                MerchantCode = MerchantCode,
                ModernTerminalType = ModernTerminalType,
                DestCommandID = DestCommandID
            };
            return result;
        }

        public int ChargeType
        {
            get { return _chargeType; }
            set { _chargeType = value; }
        }

        public string VerifyIndex
        {
            get { return _verifyIndex; }
            set { _verifyIndex = value; }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }

        public decimal PayAmount
        {
            get { return _payAmount; }
            set { _payAmount = value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
