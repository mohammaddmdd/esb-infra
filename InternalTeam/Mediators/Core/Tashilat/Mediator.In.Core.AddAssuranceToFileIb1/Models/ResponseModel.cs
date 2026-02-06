using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddAssuranceToFileIb1.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.AssuranceUsageVO")]
    public class AssuranceUsageVO : GeneralVO
    {
        [XmlElement(ElementName = "assuranceSerial")]
        public string AssuranceSerial { get; set; }

        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [XmlElement(ElementName = "assuranceType")]
        public string AssuranceType { get; set; }

        [XmlElement(ElementName = "assuranceTypeCode")]
        public string AssuranceTypeCode { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.AssuranceUsageVO")]
        public AssuranceUsageVO AssuranceUsageVO { get; set; }
    }
}