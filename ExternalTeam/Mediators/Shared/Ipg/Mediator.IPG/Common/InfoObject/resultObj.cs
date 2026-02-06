using System.Collections.Generic;

namespace Fanap.IPG.Common.InfoObject
{
    public class resultObj
    {
        private string _action;
        private string _invoiceNumber;
        private string _transactionReferenceID;
        private string _invoiceDate;
        private int _merchantcode;
        private int _terminalcode;
        private List<billResult> _billResults;
        private bool _result;
        private string _resultMessage;
        private long _refrenceNumber;
        private int _traceNumber;
        private string _transactionDate;
        private decimal _amount;
        private chargeCard _chargecard;
        private string _irPrRecordRs;
        private int _company;

        //private Int64? _batchBillNumber;

        public resultObj()
        {

        }

        //public Int64? batchBillNumber
        //{
        //    get { return _batchBillNumber; }
        //    set { _batchBillNumber = value; }
        //}
        public string action
        {
            get { return _action; }
            set { _action = value; }
        }
        public string invoiceNumber
        {
            get { return _invoiceNumber; }
            set { _invoiceNumber = value; }
        }
        public string transactionReferenceID
        {
            get { return _transactionReferenceID; }
            set { _transactionReferenceID = value; }
        }
        public string invoiceDate
        {
            get { return _invoiceDate; }
            set { _invoiceDate = value; }
        }
        public int merchantCode
        {
            get { return _merchantcode; }
            set { _merchantcode = value; }
        }
        public int terminalCode
        {
            get { return _terminalcode; }
            set { _terminalcode = value; }
        }
        public List<billResult> billResults
        {
            get { return _billResults; }
            set { _billResults = value; }
        }
        public bool result
        {
            get { return _result; }
            set { _result = value; }
        }
        public string resultMessage
        {
            get { return _resultMessage; }
            set { _resultMessage = value; }
        }
        public long referenceNumber
        {
            get { return _refrenceNumber; }
            set { _refrenceNumber = value; }
        }
        public int traceNumber
        {
            get { return _traceNumber; }
            set { _traceNumber = value; }
        }
        public string transactionDate
        {
            get { return _transactionDate; }
            set { _transactionDate = value; }
        }
        public decimal amount
        {
            get { return _amount; }
            set { _amount = value; }
        }
        public chargeCard chargeCard
        {
            get { return _chargecard; }
            set { _chargecard = value; }

        }
        public string irPrRecordRs
        {
            get {return _irPrRecordRs;}
            set {_irPrRecordRs = value;}
        }

        public int company
        {
            get { return _company; }
            set { _company = value; }
        }
        public string ToXML(MessageCode transKind)
        {
            string result = "";
            result += ("<?xml version=\"1.0\" encoding=\"utf-8\"?>\n");
            result += ("<resultObj>\n");
            result += ("<result>" + _result + "</result>\n");
            result += ("<action>" + _action + "</action>\n");
            result += ("<transactionReferenceID>" + _transactionReferenceID + "</transactionReferenceID>\n");
            result += ("<invoiceNumber>" + _invoiceNumber + "</invoiceNumber>\n");
            result += ("<invoiceDate>" + _invoiceDate + "</invoiceDate>\n");
            result += ("<merchantCode>" + _merchantcode + "</merchantCode>\n");
            result += ("<terminalCode>" + _terminalcode + "</terminalCode>\n");
            result += ("<amount>" + _amount + "</amount>\n");
            
            if (transKind == MessageCode.EPayment || transKind==MessageCode.ChargeCard || transKind==MessageCode.Refund || transKind==MessageCode.MCITopup)
            {
                result += ("<traceNumber>" + _traceNumber + "</traceNumber>\n");
                result += ("<referenceNumber>" + _refrenceNumber + "</referenceNumber>\n");
                result += ("<transactionDate>" + _transactionDate + "</transactionDate>\n");

                if(!string.IsNullOrEmpty(_irPrRecordRs))
                    result += ("<irPrRecordRs>" + _irPrRecordRs + "</irPrRecordRs>\n");
                if(transKind==MessageCode.ChargeCard && _result)
                {
                    result += ("<chargeCard>\n");
                    result += ("<cardPin>" + _chargecard.cardPin + "</cardPin>\n");
                    result += ("<cardSerial>" + _chargecard.cardSerial + "</cardSerial>\n");
                    result += ("<cardRealAmount>" + _chargecard.cardRealAmount + "</cardRealAmount>\n");
                    result += ("</chargeCard>\n");
                }
            }
            if (transKind == MessageCode.BillPayment)
            {
                result += ("<resultMessage>" + _resultMessage + "</resultMessage>\n");
                //result += ("<batchBillNumber>" + _batchBillNumber.ToSafeString() + "</batchBillNumber>\n");
                result += ("<billResults>\n");
                if (_billResults != null)
                {
                    for (int i = 0; i < _billResults.Count; i++)
                    {
                        result += ("<billResult>\n");
                        result += ("<billID>" + _billResults[i].billID + "</billID>\n");
                        result += ("<paymentID>" + _billResults[i].paymentID + "</paymentID>\n");
                        result += ("<result>" + _billResults[i].result + "</result>\n");
                        result += ("<message>" + _billResults[i].message + "</message>\n");
                        result += ("<traceNumber>" + _billResults[i].traceNumber + "</traceNumber>\n");
                        result += ("<referenceNumber>" + _billResults[i].referenceNumber + "</referenceNumber>\n");
                        result += ("<transactionDate>" + _billResults[i].transactionDate + "</transactionDate>\n");
                        result += ("</billResult>\n");
                    }
                }
                result += ("</billResults>\n");
            }

            if (transKind == MessageCode.MCITopup)
            {
                result += ("<company>" + _company + "</company>\n");
            }
            result += ("</resultObj>\n");
            return result;
        }
    }
}
