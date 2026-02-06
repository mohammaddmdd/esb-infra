using System.Xml.Serialization;

namespace Mediator.In.Core.GroupPaymentInquiry.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO")]
    public class ResponseModel
    {
		[XmlElement(ElementName = "fileName")]
		public string FileName { get; set; }
		[XmlElement(ElementName = "state")]
		public string State { get; set; }
		[XmlElement(ElementName = "lineCount")]
		public string LineCount { get; set; }
		[XmlElement(ElementName = "totalAmount")]
		public string TotalAmount { get; set; }
		[XmlElement(ElementName = "totalInternalAmount")]
		public string TotalInternalAmount { get; set; }
		[XmlElement(ElementName = "totalACHAmount")]
		public string TotalACHAmount { get; set; }
		[XmlElement(ElementName = "totalSatnaAmount")]
		public string TotalSatnaAmount { get; set; }
		[XmlElement(ElementName = "totalCommissionACHAmount")]
		public string TotalCommissionACHAmount { get; set; }
		[XmlElement(ElementName = "totalCommissionSatnaAmount")]
		public string TotalCommissionSatnaAmount { get; set; }
		[XmlElement(ElementName = "countACH")]
		public string CountACH { get; set; }
		[XmlElement(ElementName = "totalCommissionInternalAmount")]
		public string TotalCommissionInternalAmount { get; set; }
		[XmlElement(ElementName = "internalRecordCount")]
		public string InternalRecordCount { get; set; }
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
