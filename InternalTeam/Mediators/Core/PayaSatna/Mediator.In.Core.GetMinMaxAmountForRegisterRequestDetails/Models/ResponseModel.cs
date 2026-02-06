using System.Xml.Serialization;

namespace Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails.Models
{
    
	[XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHMinMaxAmountForRegisterRequestReturnVO")]
	public class ResponseModel
	{
	[XmlElement(ElementName = "achMinPayOrderAmount")]
	public string AchMinPayOrderAmount { get; set; }
	[XmlElement(ElementName = "achMaxPayOrderAmount")]
	public string AchMaxPayOrderAmount { get; set; }
	[XmlElement(ElementName = "satnaMinPayOrderAmount")]
	public string SatnaMinPayOrderAmount { get; set; }
	[XmlElement(ElementName = "satnaMaxPayOrderAmount")]
	public string SatnaMaxPayOrderAmount { get; set; }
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
