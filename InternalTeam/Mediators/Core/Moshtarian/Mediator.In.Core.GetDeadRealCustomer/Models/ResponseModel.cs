using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetDeadRealCustomer.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.DeadPodRealCustomerVO")]
    public class Response
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }

        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }

        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }

        [XmlElement(ElementName = "birthCertificateNumber")]
        public string BirthCertificateNumber { get; set; }

        [XmlElement(ElementName = "isLiveStatus")]
        public string IsLiveStatus { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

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