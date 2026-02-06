using System.Xml.Serialization;

namespace Mediator.Core.AssuranceSearchIb
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchAssuranceVO")]
    public class SearchAssuranceVO
    {
        [XmlElement(ElementName = "mortgagePrice")]
        public string MortgagePrice { get; set; }
        [XmlElement(ElementName = "assuranceType")]
        public string AssuranceType { get; set; }
        [XmlElement(ElementName = "assurancePrice")]
        public string AssurancePrice { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [XmlElement(ElementName = "usedMortgagePrice")]
        public string UsedMortgagePrice { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "assuranceTypeCode")]
        public string AssuranceTypeCode { get; set; }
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
