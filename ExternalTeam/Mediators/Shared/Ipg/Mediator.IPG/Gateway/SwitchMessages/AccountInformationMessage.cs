using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class AccountInformationMessage :FinancialMessage
    {
        private string _destinationAccNum;
        private string _language;

        public AccountInformationMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.AccountInformation;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public static AccountInformationMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestGetAccountInformation inputRequest)
        {
            return new AccountInformationMessage(dispatcherMessage, logger)
            {
                IP = inputRequest.ClientIP,
                AppName = inputRequest.AppName,
                Email = inputRequest.ClientEmail,
                CardNumber = inputRequest.CardNumber,
                TransactionId = inputRequest.TransactionId,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInGetBalance].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                DestinationAccNum =inputRequest.DestinationAccountNumber,
                Languange = inputRequest.Language.ToString(),
            };
        }
        public override string ToXML(bool isForSend)
        {
            string result = "";

            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <destinationCardNum>" + _destinationAccNum + "</destinationCardNum>";
            result += "     <language>" + _language + "</language>";
            
            return ToXMLBase(isForSend,result);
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
            AccountInformationReverse result = new AccountInformationReverse(dispatcherMessage,logger)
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
   
        public string DestinationAccNum
        {
            get { return _destinationAccNum; }
            set { _destinationAccNum = value; }
        }
      
        public string Languange
        {
            get { return _language; }
            set { _language = value; }
        }
    }
}
