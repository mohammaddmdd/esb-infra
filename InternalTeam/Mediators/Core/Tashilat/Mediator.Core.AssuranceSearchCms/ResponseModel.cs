using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.AssuranceSearchCms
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
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "mortgageDate")]
        public string MortgageDate { get; set; }
        [XmlElement(ElementName = "mortgageDuration")]
        public string MortgageDuration { get; set; }
        [XmlElement(ElementName = "remainingPrice")]
        public string RemainingPrice { get; set; }
        [XmlElement(ElementName = "assuranceType")]
        public string AssuranceType { get; set; }
        [XmlElement(ElementName = "assurancePrice")]
        public string AssurancePrice { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "assuranceUsageVOs")]
        public AssuranceUsageVOs AssuranceUsageVOs { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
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
