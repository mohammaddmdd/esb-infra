using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class PreferredAccountMessage : FinancialMessage
    {
        private int _index;
        public PreferredAccountMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.PreferredAccount;
            TerminalCode = _myTerminalID;
            MerchantCode = _myMerchantID;
            IsReversible = true;
        }

        public override string ToXML(bool isForSend)
        {
            string result = "";

            result += GetCardXMLTags();
            result += "     <PreferIndex>" + _index + "</PreferIndex>";
            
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
            PreferredAccountReverse result = new PreferredAccountReverse(dispatcherMessage, logger)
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

        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }
    }
}
