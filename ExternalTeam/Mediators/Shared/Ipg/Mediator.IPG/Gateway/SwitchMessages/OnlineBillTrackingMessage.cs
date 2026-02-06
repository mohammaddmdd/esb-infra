using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class OnlineBillTrackingMessage:FinancialMessage
    {
        private string _onlineBillRef;
        private decimal _amount;
        private int _company;

        public OnlineBillTrackingMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
			Code = MessageCode.OnlineBillTracking;
		    MerchantCode = _myMerchantID;
		    TerminalCode = _myTerminalID;
            IsReversible = false;
        }

        public override string ToXML(bool isForSend)
		{
            string result = "";

		    result += GetCardXMLTags();

            result += "     <onlineBillRef>" + _onlineBillRef + "</onlineBillRef>";
            result += "     <company>" + _company + "</company>";
            result += "     <amount>" + _amount +"</amount>";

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
            OnlineBillTrackingReverse result = new OnlineBillTrackingReverse(dispatcherMessage, logger)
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

        public string OnlineBillRef
        {
            get { return _onlineBillRef; }
            set { _onlineBillRef = value; }
        }

        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }

        public int Company
        {
            get { return _company; }
            set { _company = value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
