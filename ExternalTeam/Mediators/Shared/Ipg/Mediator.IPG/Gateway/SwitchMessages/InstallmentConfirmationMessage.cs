using Fanap.IPG.Common;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentConfirmationMessage : FinancialMessage
    {
        
        private decimal _installmentAmount;
        private int _installationNumber;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">Confirmation Or  Installment</param>
        public InstallmentConfirmationMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code=MessageCode.InstallmentConfirmation;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }
        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
                //_seqCounter = CacheManagerSeqCounter.Next();//GetNextSeqNumber();//Redis Change
            }
            string result = "";
            result += "<?xml version=\"1.0\"?>";
            result += "<command>";
            result += "     <commandID>" + _code + "</commandID>";
            result += "     <referenceNumber>" + _referenceNumber + "</referenceNumber>";
            result += "     <seqCounter>" + _seqCounter + "</seqCounter>";
            result += "     <merchantCode>" + _merchantCode + "</merchantCode>";
            result += "     <terminalCode>" + _terminalCode + "</terminalCode>";
            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <pin2>" + _pin2 + "</pin2>";
            result += "     <cvv2>" + _cvv2 + "</cvv2>";
            result += "     <expireYear>" + _expireYear + "</expireYear>";
            result += "     <expireMonth>" + _expireMonth + "</expireMonth>";           
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
            result += "     <IP>" + _ip + "</IP>";
            result += "     <eMail>" + _email + "</eMail>";
            result += "     <terminalType>" + TerminalType + "</terminalType>";
            result += "     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>";

            result += "     <InstallationNumber>" + InstallationNumber + "</InstallationNumber>";
            result += "     <Amount>" + InstallmentAmount + "</Amount>";

            result += "</command>";
            base.RefineXML(ref result);
            return result;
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
            InstallmentConfirmationReverse result = new InstallmentConfirmationReverse(dispatcherMessage, logger);
            return result;
        }

        public decimal InstallmentAmount
        {
            get { return _installmentAmount; }
            set { _installmentAmount = value; }
        }
        public int InstallationNumber
        {
            get { return _installationNumber; }
            set { _installationNumber = value; }
        }
        }
        //public override string ToString()
        //{
        //    return ToXML();
        //}

}