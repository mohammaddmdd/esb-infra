using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.RegisterMandateRequest.Models
{
	[XmlRoot(ElementName = "com.fanap.business.report.valueobjects.directdebit.MandateRequestRegistrationServiceVO")]
	public class MandateRequestRegistrationServiceVO
	{
		[XmlElement(ElementName = "mandateRequestId")]
		public string MandateRequestId { get; set; } = "";
		[XmlElement(ElementName = "registerDate")]
		public string RegisterDate { get; set; } = "";
		[XmlElement(ElementName = "referredDocNo")]
		public string ReferredDocNo { get; set; } = "";
		[XmlElement(ElementName = "isDebtor")]
		public string IsDebtor { get; set; } = "";
		[XmlElement(ElementName = "customerNumber")]
		public string CustomerNumber { get; set; } = "";
		[XmlElement(ElementName = "debtorNationality")]
		public string DebtorNationality { get; set; } = "";
		[XmlElement(ElementName = "debtorName")]
		public string DebtorName { get; set; } = "";
		[XmlElement(ElementName = "debtorId")]
		public string DebtorId { get; set; } = "";
		[XmlElement(ElementName = "debtorRegistrationNo")]
		public string DebtorRegistrationNo { get; set; } = "";
		[XmlElement(ElementName = "debtorMobileNumber")]
		public string DebtorMobileNumber { get; set; } = "";
		[XmlElement(ElementName = "debtorPostalCode")]
		public string DebtorPostalCode { get; set; } = "";
		[XmlElement(ElementName = "debtorAddress")]
		public string DebtorAddress { get; set; } = "";
		[XmlElement(ElementName = "debtorEmailAddress")]
		public string DebtorEmailAddress { get; set; } = "";
		[XmlElement(ElementName = "debtorBankName")]
		public string DebtorBankName { get; set; } = "";
		[XmlElement(ElementName = "debtorIban")]
		public string DebtorIban { get; set; } = "";
		[XmlElement(ElementName = "debtorBranchCode")]
		public string DebtorBranchCode { get; set; } = "";
		[XmlElement(ElementName = "creditorNationality")]
		public string CreditorNationality { get; set; } = "";
		[XmlElement(ElementName = "creditorName")]
		public string CreditorName { get; set; } = "";
		[XmlElement(ElementName = "creditorNationalCode")]
		public string CreditorNationalCode { get; set; } = "";
		[XmlElement(ElementName = "debtorNationalCode")]
		public string DebtorNationalCode { get; set; } = "";
		[XmlElement(ElementName = "creditorRegistrationNo")]
		public string CreditorRegistrationNo { get; set; } = "";
		[XmlElement(ElementName = "creditorMobileNumber")]
		public string CreditorMobileNumber { get; set; } = "";
		[XmlElement(ElementName = "creditorPostalCode")]
		public string CreditorPostalCode { get; set; } = "";
		[XmlElement(ElementName = "creditorAddress")]
		public string CreditorAddress { get; set; } = "";
		[XmlElement(ElementName = "creditorEmailAddress")]
		public string CreditorEmailAddress { get; set; } = "";
		[XmlElement(ElementName = "creditorBankName")]
		public string CreditorBankName { get; set; } = "";
		[XmlElement(ElementName = "creditorIban")]
		public string CreditorIban { get; set; } = "";
		[XmlElement(ElementName = "creditorBranchCode")]
		public string CreditorBranchCode { get; set; } = "";
		[XmlElement(ElementName = "creditorId")]
		public string CreditorId { get; set; } = "";
		[XmlElement(ElementName = "maxAmount")]
		public string MaxAmount { get; set; } = "";
		[XmlElement(ElementName = "period")]
		public string Period { get; set; } = "";
		[XmlElement(ElementName = "fromDate")]
		public string FromDate { get; set; } = "";
		[XmlElement(ElementName = "remainingAmountDepositNumber")]
		public string RemainingAmountDepositNumber { get; set; } = "";
		[XmlElement(ElementName = "referredDocType")]
		public string ReferredDocType { get; set; } = "";
		[XmlElement(ElementName = "toDate")]
		public string ToDate { get; set; } = "";
		[XmlElement(ElementName = "state")]
		public string State { get; set; } = "";
		[XmlElement(ElementName = "referredDocDate")]
		public string ReferredDocDate { get; set; } = "";
		[XmlElement(ElementName = "rsCode")]
		public string RsCode { get; set; } = "";
		[XmlElement(ElementName = "transactionCode")]
		public string TransactionCode { get; set; } = "";
		[XmlElement(ElementName = "otherValues")]
		public string OtherValues { get; set; } = "";
		[XmlElement(ElementName = "errorMessage")]
		public string ErrorMessage { get; set; } = "";
		[XmlElement(ElementName = "responseTimeMillis")]
		public string ResponseTimeMillis { get; set; } = "";
		[XmlElement(ElementName = "requestDateTime")]
		public string RequestDateTime { get; set; } = ""; 
		[XmlElement(ElementName = "responseDateTime")]
		public string ResponseDateTime { get; set; } = ""; 
		[XmlElement(ElementName = "registrationNo")]
		public string RegistrationNo { get; set; } = ""; 

	}

	[XmlRoot(ElementName = "com.fanap.business.report.valueobjects.directdebit.MandateRequestRegistrationServiceVOs")]
	public class MandateRequestRegistrationServiceVOs
	{
		[XmlElement(ElementName = "rsCode")]
		public string RsCode { get; set; } = "";
		[XmlElement(ElementName = "transactionCode")]
		public string TransactionCode { get; set; } = "";
		[XmlElement(ElementName = "otherValues")]
		public string OtherValues { get; set; } = "";
		[XmlElement(ElementName = "errorMessage")]
		public string ErrorMessage { get; set; } = "";
		[XmlElement(ElementName = "responseTimeMillis")]
		public string ResponseTimeMillis { get; set; } = "";
		[XmlElement(ElementName = "requestDateTime")]
		public string RequestDateTime { get; set; } = "";
		[XmlElement(ElementName = "responseDateTime")]
		public string ResponseDateTime { get; set; } = "";
	}
}