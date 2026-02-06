using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.PodTransactionInquiry
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.InquiryPodStatusReturnVO")]
    public class InquiryPodStatusReturnVO {
	[XmlElement(ElementName = "transactionIdentifications")]
    public string TransactionIdentifications { get; set; }
    [XmlElement(ElementName = "depositNumber")]
    public string DepositNumber { get; set; }
    [XmlElement(ElementName = "fromDate")]
    public string FromDate { get; set; }
    [XmlElement(ElementName = "toDate")]
    public string ToDate { get; set; }
    [XmlElement(ElementName = "fromTime")]
    public string FromTime { get; set; }
    [XmlElement(ElementName = "toTime")]
    public string ToTime { get; set; }
    [XmlElement(ElementName = "documentTransactionNumber")]
    public string DocumentTransactionNumber { get; set; }
    [XmlElement(ElementName = "achTotalAmount")]
    public int AchTotalAmount { get; set; }
    [XmlElement(ElementName = "shaparakTotalAmount")]
    public int ShaparakTotalAmount { get; set; }
    [XmlElement(ElementName = "totalAmount")]
    public int TotalAmount { get; set; }
    [XmlElement(ElementName = "determinePodStatusRequestDateTime")]
    public string DeterminePodStatusRequestDateTime { get; set; }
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
