using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class HotCardMessage : FinancialMessage
    {
        public HotCardMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.HotCard;
            TerminalCode = _myTerminalID;
            MerchantCode = _myMerchantID;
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

        public override ReverseMessage ToReverseMSG()
        {
            HotCardReverse result = new HotCardReverse(dispatcherMessage, logger)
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
