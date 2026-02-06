using System;
using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class CardAuthorizeMessage : FinancialMessage
    {
        public CardAuthorizeMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.CardAuthorize;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }
        
        public override string ToISO(bool isForSend)
        {
            throw new NotImplementedException();
        }
      
        public override ReverseMessage ToReverseMSG()
        {
            throw new NotImplementedException();
        }

        public override string ToXML(bool isForSend)
        {
            return ToXMLBase(isForSend,    GetCardXMLTags());
        }
      
        public override string ToString()
        {
            return ToXML();
        }
    }
}