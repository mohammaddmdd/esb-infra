using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.core.SearchChequeBySayadId.Models
{

	[XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeSearchLightVO")]
	public class ChequeSearchLightVO
	{
		[XmlElement(ElementName = "chequeNumber")]
		public string ChequeNumber { get; set; }
		[XmlElement(ElementName = "commitedChequeDeposit")]
		public string CommitedChequeDeposit { get; set; }
		[XmlElement(ElementName = "chequeState")]
		public string ChequeState { get; set; }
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
		[XmlElement(ElementName = "codeState")]
		public string CodeState { get; set; }
	}
}

