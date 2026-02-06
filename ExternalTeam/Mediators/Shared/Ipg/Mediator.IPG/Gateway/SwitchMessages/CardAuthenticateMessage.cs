using Fanap.IPG.Common;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using SharedLibrary_Temp;

namespace IPG.Gateway.SwitchMessages
{
    public class CardAuthenticateMessage :FinancialMessage
    {
        public CardAuthenticateMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.CardAuthenticate;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public static CardAuthenticateMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestCardAuthenticate inputRequest)
        {
            return new CardAuthenticateMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                Cvv2 = inputRequest.Cvv2,
                Pin2 = inputRequest.Pin2,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,                                        
                IP = inputRequest.ClientIP,
                Email = inputRequest.ClientEmail,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,                
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,
                Track2 = inputRequest.Track2,
                Pin1 = inputRequest.Pin1,                 
            };
        }

        public override string ToXML(bool isForSend)
        {
            string result = "";

            if (!string.IsNullOrEmpty(_track2))
            {
                result += "     <pin2>" + _pinBlock + "</pin2>";
                result += "     <trk2>" + _track2 + "</trk2>";
            }
            else
            {
                result += GetCardXMLTags();
            }
            
            return ToXMLBase(isForSend,result);
        }

        public override string ToISO(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override ReverseMessage ToReverseMSG()
        {
            CardAuthenticateReverse result = new CardAuthenticateReverse(dispatcherMessage, logger)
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
    }
}