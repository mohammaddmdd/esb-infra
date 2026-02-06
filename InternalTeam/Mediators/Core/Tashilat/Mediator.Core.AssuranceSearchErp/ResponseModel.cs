using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.AssuranceSearchErp
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.AssuranceVO")]
    public class AssuranceVO
    {
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
        [XmlElement(ElementName = "remainingPrice")]
        public string RemainingPrice { get; set; }
        [XmlElement(ElementName = "assurancePrice")]
        public string AssurancePrice { get; set; }
        [XmlElement(ElementName = "mortgagePrice")]
        public string MortgagePrice { get; set; }
        [XmlElement(ElementName = "assuranceTypeName")]
        public string AssuranceTypeName { get; set; }
        [XmlElement(ElementName = "assuranceTypeCode")]
        public string AssuranceTypeCode { get; set; }
        [XmlElement(ElementName = "usedMortgagePrice")]
        public string UsedMortgagePrice { get; set; }
        [XmlElement(ElementName = "actualUsedMortgagePrice")]
        public string ActualUsedMortgagePrice { get; set; }
        [XmlElement(ElementName = "mortgageDuration")]
        public string MortgageDuration { get; set; }
        [XmlElement(ElementName = "estateMainPlaqueNumber")]
        public string EstateMainPlaqueNumber { get; set; }
        [XmlElement(ElementName = "estateSecondaryPlaqueNumber")]
        public string EstateSecondaryPlaqueNumber { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }
    }

    [XmlRoot(ElementName = "assuranceVOs")]
    public class AssuranceVOs
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.AssuranceVO")]
        public List<AssuranceVO> AssuranceVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchAssuranceVO")]
    public class SearchAssuranceVO
    {
        [XmlElement(ElementName = "assuranceVOs")]
        public AssuranceVOs AssuranceVOs { get; set; }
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
