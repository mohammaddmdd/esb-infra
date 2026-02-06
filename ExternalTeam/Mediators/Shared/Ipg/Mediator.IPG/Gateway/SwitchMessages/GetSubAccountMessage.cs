using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class GetSubAccountMessage : FinancialMessage
    {
        public GetSubAccountMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
			Code = MessageCode.GetSubAccount;
		    MerchantCode = _myMerchantID;
		    TerminalCode = _myTerminalID;
            IsReversible = true;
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
    
        public override string ToString()
        {
            return ToXML();
        }

        public override ReverseMessage ToReverseMSG()
        {

            GetSubAccountReverse result = new GetSubAccountReverse(dispatcherMessage, logger)
            {
                ReferenceNumber = ReferenceNumber,
                OMTransactionDate = TransactionDate,
                OMReferenceNumber = ReferenceNumber,
                OMSeqCounter = SeqCounter,
                CardNumber = CardNumber,
                Track2 = Track2,
                TerminalCode = TerminalCode,
                MerchantCode = MerchantCode,
                ModernTerminalType = ModernTerminalType,

            };
            return result;
        }
    }
}