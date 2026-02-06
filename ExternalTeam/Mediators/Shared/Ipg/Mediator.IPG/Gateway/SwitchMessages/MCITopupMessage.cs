using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace IPG.Gateway.SwitchMessages
{
    public class MCITopupMessage : FinancialMessage
    {
        private int _chargeCardAmount;
        private int _company;
        private string _phoneNumber;
        private string _topupType;
        private int _chargeType;
        private string _verifyIndex;

        public MCITopupMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.MCITopup;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        #if (PspPasargad || DEBUG)
            IsReversible = false;
        #endif
        }

        public override string ToXML(bool isForSend)
        {
            var result = new StringBuilder();
            result.Append(GetCardXMLTags());
            result.Append("     <amount>" + _chargeCardAmount + "</amount>");
            result.Append("     <phoneNumber>" + _phoneNumber + "</phoneNumber>");
            result.Append("     <company>" + _company + "</company>");

            if (!string.IsNullOrEmpty(_topupType))
                result.Append("     <topupType>" + _topupType + "</topupType>");

            if (dispatcherMessage.ApiOptions[SettingConst.SendDestCommandIDToSW].ToSafeBool() && _destCommandID.ToSafeInt() != 0)
                result.Append("     <destCommandID>" + _destCommandID + "</destCommandID>");

            if (dispatcherMessage.ApiOptions[SettingConst.HasTopupExtraFields].ToSafeBool())
            {
                result.Append("     <chargeType>" + _chargeType + "</chargeType>");
                result.Append("     <verifyIndex>" + _verifyIndex + "</verifyIndex>");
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
            MCITopupReverse result = new MCITopupReverse(dispatcherMessage, logger)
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

        public int ChargeCardAmount
        {
            get { return _chargeCardAmount; }
            set { _chargeCardAmount = (int)value; }
        }

        public int Company
        {
            get { return _company; }
            set { _company = value; }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }
        public override string ToString()
        {
            return ToXML();
        }
        public string TopupType
        {
            get { return _topupType; }
            set { _topupType = value; }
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

        //public string ToShortFormStr()
        //{
        //    string result = "";

        //    result += "     <phoneNumber>" + _phoneNumber + "</phoneNumber>";
        //    result += "     <company>" + _company + "</company>";

        //    if (!(string.IsNullOrEmpty(_topupType)))
        //        result += "     <topupType>" + _topupType + "</topupType>";

        //    if (Settings.SendDestCommandIDToSW)
        //        if (_destCommandID.ToSafeInt() != 0)
        //            result += "     <destCommandID>" + _destCommandID + "</destCommandID>";

        //    return base.ToShortFormString(result);
        //}
    }
}
