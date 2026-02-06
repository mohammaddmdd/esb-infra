using Fanap.IPG.Common;
using Mediator.IPG.Models.InputModels;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using MySqlX.XDevAPI.CRUD;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;

namespace IPG.Gateway.SwitchMessages
{
    public class CardInformationMessage : FinancialMessage
    {
        private string _destinationCardNum;
        private string _language;

        public CardInformationMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage,_logger)
        {
            Code = MessageCode.CardInformation;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }
     
        public CardInformationMessage(MessageCode messageCode, DispatcherMessage _dispatcherMessage,ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = messageCode;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public static CardInformationMessage Create(DispatcherMessage dispatcherMessage,ILogger logger, InputRequestGetCardInfo input)
        {
            return new CardInformationMessage(dispatcherMessage,logger)
            {
                CardNumber = input.SourceCardNumber,
                DestinationCardNum = input.DestinationCardNumber,
                Languange = input.Language.ToString(),
                IP = input.ClientIP,
                Email = input.ClientEmail,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((input.Terminal == ModernTerminal.MobileGPRS) || (input.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : input.Terminal,
                AppName = input.AppName,
                CardHolderMobileNo = input.ClientMobileNumber,
            };
        }
      
        public override string ToXML(bool isForSend)
        {
            var sb = new StringBuilder();
            sb.Append("     <cardNumber>" + _cardNumber + "</cardNumber>");
            sb.Append("     <destinationCardNum>" + _destinationCardNum + "</destinationCardNum>");
            sb.Append("     <language>" + _language + "</language>");
            return ToXMLBase(isForSend, sb.ToString());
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
            CardInformationReverse result = new CardInformationReverse(dispatcherMessage, logger)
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
      
        public string DestinationCardNum
        {
            get { return _destinationCardNum; }
            set { _destinationCardNum = value; }
        }
     
        public string Languange
        {
            get { return _language; }
            set { _language = value; }
        }
    }
}
