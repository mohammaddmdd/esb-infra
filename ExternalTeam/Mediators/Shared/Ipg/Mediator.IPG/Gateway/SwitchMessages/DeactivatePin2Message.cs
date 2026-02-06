using System;
using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class DeactivatePin2Message :FinancialMessage
    {
        public DeactivatePin2Message(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.DeactivatePin2;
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
            throw new NotImplementedException();
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override ReverseMessage ToReverseMSG()
        {
            DeactivatePin2Reverse result = new DeactivatePin2Reverse(dispatcherMessage, logger)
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