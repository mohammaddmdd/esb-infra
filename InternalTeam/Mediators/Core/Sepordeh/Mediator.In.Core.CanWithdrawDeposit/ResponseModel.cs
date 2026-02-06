using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.CanWithdrawDeposit
{
		[XmlRoot(ElementName = "customerNumbers")]
		public class CustomerNumbers
		{
			[XmlElement(ElementName = "long")]
			public List<string> Long { get; set; }
		}

		[XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.WithdrawRightVO")]
		public class WithdrawRightVO {
		[XmlElement(ElementName = "depositNumber")]
		public string DepositNumber { get; set; }
		[XmlElement(ElementName = "date")]
		public string Date { get; set; }
		[XmlElement(ElementName = "customerNumbers")]
		public CustomerNumbers CustomerNumbers { get; set; }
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
