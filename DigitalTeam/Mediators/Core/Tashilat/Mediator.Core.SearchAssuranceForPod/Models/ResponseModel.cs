using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.Core.SearchAssuranceForPod.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchAssuranceUsageVO")]
    public class SearchAssuranceUsageVO
    {
        [XmlElement(ElementName = "system")]
        public string System { get; set; }

        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }
    }

    [XmlRoot(ElementName = "assuranceUsageVOs")]
    public class AssuranceUsageVOs
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchAssuranceUsageVO")]
        public List<SearchAssuranceUsageVO> SearchAssuranceUsageVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchAssuranceVO")]
    public class SearchAssuranceVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }

        [XmlElement(ElementName = "assuranceSerial")]
        public string AssuranceSerial { get; set; }

        [XmlElement(ElementName = "assuranceType")]
        public string AssuranceType { get; set; }

        [XmlElement(ElementName = "mortgageDate")]
        public string MortgageDate { get; set; }

        [XmlElement(ElementName = "mortgageDuration")]
        public string MortgageDuration { get; set; }

        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }

        [XmlElement(ElementName = "assuranceUsageVOs")]
        public AssuranceUsageVOs AssuranceUsages { get; set; }

        [XmlElement(ElementName = "assuranceTypeCode")]
        public string AssuranceTypeCode { get; set; }

        [XmlElement(ElementName = "assurancePrice")]
        public string AssurancePrice { get; set; }

        [XmlElement(ElementName = "mortgagePrice")]
        public string MortgagePrice { get; set; }

        [XmlElement(ElementName = "remainingPrice")]
        public string RemainingPrice { get; set; }

        [XmlElement(ElementName = "usedMortgagePrice")]
        public string UsedMortgagePrice { get; set; }

        [XmlElement(ElementName = "actualUsedMortgagePrice")]
        public string ActualUsedMortgagePrice { get; set; }

        [XmlElement(ElementName = "estateMainPlaqueNumber")]
        public string EstateMainPlaqueNumber { get; set; }

        [XmlElement(ElementName = "stateSecondaryPlaqueNumber")]
        public string EstateSecondaryPlaqueNumber { get; set; }

        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }

        [XmlElement(ElementName = "assuranceTypeId")]
        public string AssuranceTypeId { get; set; }

        [XmlElement(ElementName = "mortgageEndDate")]
        public string MortgageEndDate { get; set; }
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

    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchAssuranceVO")]
        public List<SearchAssuranceVO> SearchAssuranceVO { get; set; }
    }
}
