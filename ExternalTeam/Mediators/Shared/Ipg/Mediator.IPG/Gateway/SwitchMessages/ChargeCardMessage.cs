using Fanap.IPG.Common;
using IPG.CommonLibrary;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace IPG.Gateway.SwitchMessages
{
    public class ChargeCardMessage : FinancialMessage
    {
        private int _chargeCardAmount;
        private long _company;

        public ChargeCardMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.ChargeCard;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public static ChargeCardMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestChargeCard inputRequest)
        {
            return new ChargeCardMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                IP = inputRequest.ClientIP,
                Email = inputRequest.ClientEmail,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,                            
                TransactionId = inputRequest.TransactionId,
                TransactionDate = inputRequest.TransactionDate.ToString("yyyy/MM/dd HH:mm:ss"),                                                             
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,
                Cvv2 = inputRequest.Cvv2,                               
                Pin2 = inputRequest.Pin2,
                MerchantCode = inputRequest.MerchantCode,
                DestCommandID = (int)CommandIdType.ChareCard,
                TerminalCode = inputRequest.TerminalCode,
                ChargeCardAmount = Utility.ConvertToEnum<ChargeCardAmount>(inputRequest.Amount),
                Company = inputRequest.VoucherType                
            };
        }


        public override string ToXML(bool isForSend)
        {
            var result = new StringBuilder();
            result.Append(GetCardXMLTags());
            result.Append("     <amount>" + _chargeCardAmount + "</amount>");
            result.Append("     <company>" + _company + "</company>");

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
            ChargeCardReverse result = new ChargeCardReverse(dispatcherMessage, logger)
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

        public ChargeCardAmount ChargeCardAmount
        {
            get { return (ChargeCardAmount)_chargeCardAmount; }
            set { _chargeCardAmount = (int)value; }
        }

        public long Company
        {
            get { return _company; }
            set { _company = value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
