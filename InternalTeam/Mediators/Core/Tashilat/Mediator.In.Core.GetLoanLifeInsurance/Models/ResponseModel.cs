using System.Xml.Serialization;

namespace Mediator.In.Core.GetLoanLifeInsurance.Models
{

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.LoanLifeInsuranceReportVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }
        [XmlElement(ElementName = "lifeInsuranceNumber")]
        public string LifeInsuranceNumber { get; set; }
        [XmlElement(ElementName = "grantDate")]
        public string GrantDate { get; set; }
        [XmlElement(ElementName = "realGrantDate")]
        public string RealGrantDate { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "duration")]
        public string Duration { get; set; }
        [XmlElement(ElementName = "installmentAmount")]
        public string InstallmentAmount { get; set; }
        [XmlElement(ElementName = "lifeInsuranceAmount")]
        public string LifeInsuranceAmount { get; set; }
        [XmlElement(ElementName = "companyName")]
        public string CompanyName { get; set; }
        [XmlElement(ElementName = "lifeInsuranceReceiveType")]
        public string LifeInsuranceReceiveType { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "taxLifeInsurance")]
        public string TaxLifeInsurance { get; set; }
        [XmlElement(ElementName = "remainingLifeInsuranceAmount")]
        public string RemainingLifeInsuranceAmount { get; set; }
        [XmlElement(ElementName = "payedLifeInsuranceAmount")]
        public string PayedLifeInsuranceAmount { get; set; }
        [XmlElement(ElementName = "lifeInsurancePenaltyAmount")]
        public string LifeInsurancePenaltyAmount { get; set; }
        [XmlElement(ElementName = "lifeInsurancePayedPenaltyAmount")]
        public string LifeInsurancePayedPenaltyAmount { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "birthDateOrRegisterDate")]
        public string BirthDateOrRegisterDate { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "branch")]
        public string Branch { get; set; }
        [XmlElement(ElementName = "time")]
        public string Time { get; set; }
        [XmlElement(ElementName = "currentDate")]
        public string CurrentDate { get; set; }
        [XmlElement(ElementName = "insuredAmount")]
        public string InsuredAmount { get; set; }
        [XmlElement(ElementName = "certificateNumberOrRegisterationNumber")]
        public string CertificateNumberOrRegisterationNumber { get; set; }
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

		[XmlElement(ElementName = "PrePaymentGrantDate")]
		public string PrePaymentGrantDate { get; set; }
		[XmlElement(ElementName = "PrePaymentCompanyName")]
		public string PrePaymentCompanyName { get; set; }
		[XmlElement(ElementName = "PrePaymentAmount")]
		public string PrePaymentAmount { get; set; }
		[XmlElement(ElementName = "PrePaymentInsuredAmount")]
		public string PrePaymentInsuredAmount { get; set; }
		[XmlElement(ElementName = "PrePaymentDuration")]
		public string PrePaymentDuration { get; set; }
		[XmlElement(ElementName = "PrePaymentLifeInsuranceAmount")]
		public string PrePaymentLifeInsuranceAmount { get; set; }
		[XmlElement(ElementName = "PrePaymentInstallmentAmount")]
		public string PrePaymentInstallmentAmount { get; set; }
		[XmlElement(ElementName = "PrePaymentTaxLifeInsurance")]
		public string PrePaymentTaxLifeInsurance { get; set; }
		[XmlElement(ElementName = "PrePaymentLifeInsuranceReceiveType")]
		public string PrePaymentLifeInsuranceReceiveType { get; set; }
		[XmlElement(ElementName = "PrePaymentRemainingLifeInsuranceAmount")]
		public string PrePaymentRemainingLifeInsuranceAmount { get; set; }
		[XmlElement(ElementName = "PrePaymentPayedLifeInsuranceAmount")]
		public string PrePaymentPayedLifeInsuranceAmount { get; set; }
		[XmlElement(ElementName = "PrePaymentLifeInsurancePenaltyAmount")]
		public string PrePaymentLifeInsurancePenaltyAmount { get; set; }
		[XmlElement(ElementName = "PrePaymentLifeInsurancePayedPenaltyAmount")]
		public string PrePaymentLifeInsurancePayedPenaltyAmount { get; set; }
		 
	 
    }
}
