using Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Models;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.service.customer.serviceobjects.MailSharedVO")]
    public class MailSharedVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "mailDate")]
        public string MailDate { get; set; }
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
    }

    [XmlRoot(ElementName = "mails")]
    public class Mails
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.MailSharedVO")]
        public List<MailSharedVO> MailSharedVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.shared.serviceobjects.CategoryElementVO")]
    public class CategoryElementVO
    {
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "guiltType")]
    public class GuiltType
    {
        [XmlElement(ElementName = "com.fanap.service.shared.serviceobjects.CategoryElementVO")]
        public List<CategoryElementVO> CategoryElementVO { get; set; }
    }

    [XmlRoot(ElementName = "blacklistVO")]
    public class BlacklistVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "registrationNumber")]
        public string RegistrationNumber { get; set; }
        [XmlElement(ElementName = "registrationDate")]
        public string RegistrationDate { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "certificateNumber")]
        public string CertificateNumber { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "mails")]
        public Mails Mails { get; set; }
        [XmlElement(ElementName = "birthLocation")]
        public string BirthLocation { get; set; }
        [XmlElement(ElementName = "guiltType")]
        public GuiltType GuiltType { get; set; }
        [XmlElement(ElementName = "grayRestrictionList")]
        public GrayRestrictionList GrayRestrictionList { get; set; }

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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }

        [XmlElement(ElementName = "isInList")]
        public bool IsInList { get; set; }
        [XmlElement(ElementName = "grayLevel")]
        public GrayLevel GrayLevel { get; set; }


    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerBlacklistVO")]
    public class ResponseModel
    {

        [XmlElement(ElementName = "blacklistVO")]
        public BlacklistVO BlacklistVO { get; set; }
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

    [XmlRoot(ElementName = "grayRestrictionList")]
    public class GrayRestrictionList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.GrayRestrictionVO")]
        public List<GrayRestrictionVO> GrayRestrictionVO { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.GrayRestrictionVO")]
    public class GrayRestrictionVO
    {
	[XmlElement(ElementName = "subSystemValue")]
    public string SubSystemValue { get; set; }
    [XmlElement(ElementName = "typeValue")]
    public string TypeValue { get; set; }
    [XmlElement(ElementName = "subSystemCode")]
    public string SubSystemCode { get; set; }
    [XmlElement(ElementName = "typeCode")]
    public string TypeCode { get; set; }
}

    [XmlRoot(ElementName = "grayLevel")]
    public class GrayLevel
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

}

