using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.ViewLifeInsuranceOfLoanFile.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.ViewLifeInsuranceOfLoanFileVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }

        [XmlElement(ElementName = "lifeInsuranceNeeded")]
        public bool LifeInsuranceNeeded { get; set; }

        [XmlElement(ElementName = "hasLifeInsurance")]
        public bool HasLifeInsurance { get; set; }

        [XmlElement(ElementName = "insuranceAmount")]
        public string InsuranceAmount { get; set; }

        [XmlElement(ElementName = "breakPeriodAmount")]
        public string BreakPeriodAmount { get; set; }

        [XmlElement(ElementName = "taxAmount")]
        public string TaxAmount { get; set; }

        [XmlElement(ElementName = "companyName")]
        public string CompanyName { get; set; }

        [XmlElement(ElementName = "lifeInsuranceReceiveTypeValue")]
        public string LifeInsuranceReceiveTypeValue { get; set; }

        [XmlElement(ElementName = "deathDate")]
        public string DeathDate { get; set; }
    }
}
