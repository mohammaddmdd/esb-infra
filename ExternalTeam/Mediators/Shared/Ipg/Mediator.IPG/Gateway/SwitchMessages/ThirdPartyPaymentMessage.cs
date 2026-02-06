using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace IPG.Gateway.SwitchMessages
{
    public class ThirdPartyPaymentMessage : FinancialMessage
    {
        private string _company;
        private decimal _amount;
        private string _multiPaymentData;

        public ThirdPartyPaymentMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.ThirdPartyPayment;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public override string ToXML(bool isForSend)
        {
            var result = new StringBuilder();

            result.Append(GetCardXMLTags());
            result.Append("     <amount>" + _amount + "</amount>");
            result.Append("     <company>" + _company + "</company>");

            if (dispatcherMessage.ApiOptions[SettingConst.HasThirdPartyMultiPaymentTagToSwitch].ToSafeBool() && !string.IsNullOrEmpty(_multiPaymentData))
                result.Append("     <multiPaymentData>" + _multiPaymentData + "</multiPaymentData>");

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
            ThirdPartyPaymentReverse result = new ThirdPartyPaymentReverse(dispatcherMessage, logger)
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

        public string Company
        {
            get { return _company; }
            set { _company = value; }
        }

        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }

        public string MultiPaymentData
        {
            get { return _multiPaymentData; }
            set { _multiPaymentData = value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
