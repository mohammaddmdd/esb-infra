using System;
using System.Xml.Serialization;
using System.Collections.Generic;


namespace Mediator.In.Core.CheckIsInBlacklistByCustomerNumber.Models
{

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.BlackListRestrictionVo")]
    public class BlackListRestrictionVo
    {
        [XmlElement(ElementName = "restrictionValue")]
        public string RestrictionValue { get; set; }
        [XmlElement(ElementName = "restrictionCode")]
        public string RestrictionCode { get; set; }
    }

    [XmlRoot(ElementName = "restrictions")]
    public class Restrictions
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.BlackListRestrictionVo")]
        public List<BlackListRestrictionVo> BlackListRestrictionVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.shared.serviceobjects.CategoryElementVO")]
    public class CategoryElementVO
    {
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "reasons")]
    public class Reasons
    {
        [XmlElement(ElementName = "com.fanap.service.shared.serviceobjects.CategoryElementVO")]
        public List<CategoryElementVO> CategoryElementVO { get; set; }
    }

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
        [XmlElement(ElementName = "certificateNumber")]
        public string CertificateNumber { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "referenceReporter")]
        public string ReferenceReporter { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "restrictions")]
        public Restrictions Restrictions { get; set; }
        [XmlElement(ElementName = "reasons")]
        public Reasons Reasons { get; set; }
        [XmlElement(ElementName = "mails")]
        public Mails Mails { get; set; }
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
        [XmlElement(ElementName = "registrationNumber")]
        public string RegistrationNumber { get; set; }
        [XmlElement(ElementName = "registrationDate")]
        public string RegistrationDate { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "isInList")]
        public bool? IsInList { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerBlacklistVO")]
    public class CustomerBlacklistVO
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
}