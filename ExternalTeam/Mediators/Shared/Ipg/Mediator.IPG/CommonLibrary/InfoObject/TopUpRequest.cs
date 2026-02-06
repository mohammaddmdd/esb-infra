using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPG.CommonLibrary.InfoObject
{
    public class TopUpRequest
    {
        public string invoiceId { get; set; }
        public string destMobileNumber { get; set; }
        public string sourceMobileNumber { get; set; }
        public string productCode { get; set; }
        public string username { get; set; }
        public string amount { get; set; }
        public string cardNumber { get; set; }
        public string referenceNumber { get; set; }
        public string traceNumber { get; set; }
        public string transactionDate { get; set; }
        public string sign { get; set; }
        public string otherParams { get; set; }
        public TaavonMerchant merchant { get; set; }
        public TopUpRequest(string invoiceId, string destMobileNumber, string sourceMobileNumber, string productCode, string username, string amount, string cardNumber, string referenceNumber, string traceNumber, string transactionDate, string otherParams)
        {
            this.invoiceId = invoiceId;
            this.destMobileNumber = destMobileNumber;
            this.sourceMobileNumber = sourceMobileNumber;
            this.productCode = productCode;
            this.username = username;
            this.amount = amount;
            this.cardNumber = cardNumber;
            this.referenceNumber = referenceNumber;
            this.traceNumber = traceNumber;
            this.transactionDate = transactionDate;
            this.otherParams = otherParams;
            this.sign= SignMe(this);
        }

        private string SignMe(TopUpRequest item)
        {
            string result = string.Empty;
                result  = item.invoiceId + "|" + item.destMobileNumber + "|" + item.productCode + "|" + item.amount + "|" + item.cardNumber + "|" + item.referenceNumber + "|" + item.traceNumber + "|" + item.transactionDate;
            return result;
        }


    }
}
