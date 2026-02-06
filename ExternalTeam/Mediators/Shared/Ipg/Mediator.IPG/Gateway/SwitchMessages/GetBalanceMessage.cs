using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class GetBalanceMessage : FinancialMessage
    {
        public GetBalanceMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.GetBalance;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public static GetBalanceMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestGetBalance inputRequest)
        {
            return new  GetBalanceMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                Cvv2 = inputRequest.Cvv2.ToString(),
                Pin2 = inputRequest.Pin2.ToString(),
                ExpireMonth = inputRequest.ExpireMonth.ToString(),
                ExpireYear = inputRequest.ExpireYear.ToString(),
                Email = inputRequest.ClientEmail,
                IP = inputRequest.ClientIP,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInGetBalance].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,
                TransactionId = inputRequest.TransactionId                
            };
        }

        public override string ToXML(bool isForSend)
        {
            return ToXMLBase(isForSend, GetCardXMLTags());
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
            GetBalanceReverse result = new GetBalanceReverse(dispatcherMessage, logger)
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
