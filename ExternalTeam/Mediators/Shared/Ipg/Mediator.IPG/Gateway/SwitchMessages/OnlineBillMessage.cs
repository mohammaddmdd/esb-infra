using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class OnlineBillMessage:FinancialMessage
    {
        private string _onlineBillRef;
        private decimal _amount;
        private int _company;

        public OnlineBillMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
			Code = MessageCode.OnlineBillPayment;
		    MerchantCode = _myMerchantID;
		    TerminalCode = _myTerminalID;
        }

        public override string ToXML(bool isForSend)
		{
            string result = "";

		    result += GetCardXMLTags();

            result += "     <onlineBillRef>" + _onlineBillRef + "</onlineBillRef>";
            result += "     <company>" +_company +"</company>";
            result += "     <amount>" + _amount + "</amount>";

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
            OnlineBillReverse result = new OnlineBillReverse(dispatcherMessage, logger)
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

        public override string ToString()
        {
            return ToXML();
        }

        public new string ReferenceNumber
        {
            get { return _referenceNumber; }
            set { _referenceNumber = value; }
        }

        public int Company
        {
            get { return _company; }
            set { _company = value; }
        }
    }
}
