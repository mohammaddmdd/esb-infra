using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class GetPreferableAccountMessage : FinancialMessage
    {
        public GetPreferableAccountMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.GetPreferableAccount;
            TerminalCode = _myTerminalID;
            MerchantCode = _myMerchantID;
            IsReversible = false;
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
            GetPreferableAccountReverse result = new GetPreferableAccountReverse(dispatcherMessage, logger)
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
