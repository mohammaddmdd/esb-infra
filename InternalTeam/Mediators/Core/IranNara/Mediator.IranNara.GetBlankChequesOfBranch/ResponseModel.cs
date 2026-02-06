using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.IranNara.GetBlankChequesOfBranch
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.ChequeSheet")]
    public class ChequeSheet
    {
        [XmlElement(ElementName = "seri")]
        public string Seri { get; set; }
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
        [XmlElement(ElementName = "count")]
        public long Count { get; set; }
    }

    [XmlRoot(ElementName = "chequeSheetList")]
    public class ChequeSheetList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.ChequeSheet")]
        public List<ChequeSheet> ChequeSheet { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.BlankChequesCountInfoVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "chequeSheetList")]
        public ChequeSheetList ChequeSheetList { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
