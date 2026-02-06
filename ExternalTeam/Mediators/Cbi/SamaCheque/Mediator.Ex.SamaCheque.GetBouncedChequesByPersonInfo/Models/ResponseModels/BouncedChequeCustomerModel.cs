using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels
{

	[XmlRoot(ElementName = "BouncedChequeCustomerModel", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class BouncedChequeCustomerModel
	{
		[XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string Amount { get; set; }
		[XmlElement(ElementName = "BankCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string BankCode { get; set; }
		[XmlElement(ElementName = "BouncedAmount", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string BouncedAmount { get; set; }
		[XmlElement(ElementName = "BouncedDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string BouncedDate { get; set; }
		[XmlElement(ElementName = "BouncedReason", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public BouncedReason BouncedReason { get; set; }
		[XmlElement(ElementName = "BranchBounced", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string BranchBounced { get; set; }
		[XmlElement(ElementName = "BranchOrigin", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string BranchOrigin { get; set; }
		[XmlElement(ElementName = "ChannelKind", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string ChannelKind { get; set; }
		[XmlElement(ElementName = "CurrencyCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string CurrencyCode { get; set; }
		[XmlElement(ElementName = "CurrencyRate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string CurrencyRate { get; set; }
		[XmlElement(ElementName = "DeadlineDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string DeadlineDate { get; set; }
		[XmlElement(ElementName = "IBAN", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string IBAN { get; set; }
		[XmlElement(ElementName = "Serial", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string Serial { get; set; }
		[XmlElement(ElementName = "BouncedBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string BouncedBranchName { get; set; }
		[XmlElement(ElementName = "CustomerType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string CustomerType { get; set; }
		[XmlElement(ElementName = "IdCheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string IdCheque { get; set; }
		[XmlElement(ElementName = "OriginBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string OriginBranchName { get; set; }
	}

	[XmlRoot(ElementName = "BouncedReason", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class BouncedReason
	{
		[XmlElement(ElementName = "int", Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
		public List<int?> Int { get; set; }
	}
}
