using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Fanap.IPG.Common;
using Fanap.IPG.Common.Exceptions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    [SuppressMessage("ReSharper", "StringIndexOfIsCultureSpecific.1")]
    public class RReverseMessage : ReverseMessage
    {
        public RReverseMessage(ReturnMessage rmessage, DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            //GatewayDBDataContext db = ConnectionFactory.GetDBCon();
            //DateTime dt = Convert.ToDateTime(rmessage.TransactionDate);
            //Transaction trans = (from trn in db.Transactions
            //                     where
            //                         (trn.ReferenceNumber == rmessage.ReferenceNumber &&
            //                          trn.TransactionDate == dt)
            //                     select trn).SingleOrDefault();

            //if (trans == null) throw new LocalException("OOOOOO the transaction not in db WHYYYYYYYYYYYYY???? ", "");
            //if (trans.Result == (int)MessageResult.NotSend) throw new LocalException("OOOOOO not send Message respond WHYYYYYYYYYYYYY???? ", "");
            //if (rmessage.Result != (int)MessageResult.Success) throw new LocalException("this is not important to reverse not success message", "");

            //Code = (MessageCode) (trans.TransKind + 1000);
            //ReferenceNumber = trans.ReferenceNumber;
            //OMTransactionDate = Utility.ToFormatedString(trans.TransactionDate);
            //OMReferenceNumber = trans.ReferenceNumber;
            //OMSeqCounter = trans.SeqCounter;
            //CardNumber = trans.CardNumber;

            //TransactionDetail transExtra = (from trn in db.TransactionDetails
            //    where
            //    trn.ReferenceNumber == rmessage.ReferenceNumber &&
            //     trn.TransactionDate == dt
            //    select trn).SingleOrDefault();

            //if(transExtra!=null)
            //{
            //    TerminalCode = transExtra.TerminalCode.ToSafeInt();
            //    MerchantCode = transExtra.MerchantCode.ToSafeInt();
            //}
            //ModernTerminalType = (ModernTerminal)trans.MTerminalTyp;
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
                // _seqCounter = CacheManagerSeqCounter.Next();//GetNextSeqNumber();//Redis Change//
            }

            string result = "";
            result += "<?xml version=\"1.0\"?>";
            result += "<command>";
            result += "     <commandID>" + _code + "</commandID>";
            result += "     <referenceNumber>" + _referenceNumber + "</referenceNumber>";
            result += "     <seqCounter>" + _seqCounter + "</seqCounter>";
            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <merchantCode>" + _merchantCode + "</merchantCode>";
            result += "     <terminalCode>" + _terminalCode + "</terminalCode>";
            result += "     <originalTransactionDate>" + _omTransactionDate + "</originalTransactionDate>";
            result += "     <originalReferenceNumber>" + _omReferenceNumber + "</originalReferenceNumber>";
            result += "     <originalSeqCounter>" + _omSeqCounter + "</originalSeqCounter>";
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
            result += "     <terminalType>" + TerminalType + "</terminalType>";
            result += "     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>";
            result += "</command>";

            return result;
        }

        public override string ToISO(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
