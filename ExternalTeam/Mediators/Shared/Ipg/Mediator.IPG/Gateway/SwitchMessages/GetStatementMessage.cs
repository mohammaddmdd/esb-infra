using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.IPG.Models.InputModels;
using Microsoft.Extensions.Logging;
using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace IPG.Gateway.SwitchMessages
{
    public class GetStatementMessage : FinancialMessage
    {
        public GetStatementMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.GetStatement;
            TerminalCode = _myTerminalID;
            MerchantCode = _myMerchantID;
            IsReversible = false;
        }

        public static GetStatementMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestGetStatement inputRequest)
        {
            return new GetStatementMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                Cvv2 =inputRequest.Cvv2,
                Pin2 = inputRequest.Pin2,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,
                Email = inputRequest.ClientEmail,
                IP = inputRequest.ClientIP,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInGetBalance].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber
            };
        }
        public override string ToXML(bool isForSend)
        {
            return ToXMLBase(isForSend,GetCardXMLTags());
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
            GetStatementReverse result = new GetStatementReverse(dispatcherMessage, logger)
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
