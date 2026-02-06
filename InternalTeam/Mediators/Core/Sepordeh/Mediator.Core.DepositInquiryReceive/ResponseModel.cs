using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Mediator.Core.DepositInquiryReceive
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.newibaninquiry.IBANInquiryList")]
    public class IBANInquiryList
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "inquiryCode")]
        public string InquiryCode { get; set; }
        [XmlElement(ElementName = "isValid")]
        public bool IsValid { get; set; }
    }

    [XmlRoot(ElementName = "inquiryList")]
    public class InquiryList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.newibaninquiry.IBANInquiryList")]
        public List<IBANInquiryList> IBANInquiryList { get; set; }
    }

    [XmlRoot(ElementName = "owner")]
    public class Owner
    {
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "key")]
    public class Key
    {
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "categorizedFields")]
    public class CategorizedFields
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "possibleValues")]
    public class PossibleValues
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "category")]
    public class Category
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "categorizedFields")]
        public CategorizedFields CategorizedFields { get; set; }
        [XmlElement(ElementName = "possibleValues")]
        public PossibleValues PossibleValues { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "type")]
    public class Type
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "category")]
        public Category Category { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "cities")]
    public class Cities
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "states")]
    public class States
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "extraInfos")]
    public class ExtraInfos
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "places")]
    public class Places
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "zone")]
    public class Zone
    {
        [XmlElement(ElementName = "places")]
        public Places Places { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "localName")]
        public string LocalName { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "extraInfos")]
        public ExtraInfos ExtraInfos { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "country")]
    public class Country
    {
        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }
        [XmlElement(ElementName = "nahabCode")]
        public string NahabCode { get; set; }
        [XmlElement(ElementName = "states")]
        public States States { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "localName")]
        public string LocalName { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "extraInfos")]
        public ExtraInfos ExtraInfos { get; set; }
        [XmlElement(ElementName = "zone")]
        public Zone Zone { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "state")]
    public class State
    {
        [XmlElement(ElementName = "cities")]
        public Cities Cities { get; set; }
        [XmlElement(ElementName = "country")]
        public Country Country { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "localName")]
        public string LocalName { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "extraInfos")]
        public ExtraInfos ExtraInfos { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "city")]
    public class City
    {
        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }
        [XmlElement(ElementName = "nahabCode")]
        public string NahabCode { get; set; }
        [XmlElement(ElementName = "state")]
        public State State { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "localName")]
        public string LocalName { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "extraInfos")]
        public ExtraInfos ExtraInfos { get; set; }
        [XmlElement(ElementName = "zone")]
        public Zone Zone { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.customer.serviceobjects.SharedAddress")]
    public class SharedAddress
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "phoneNumber")]
        public string PhoneNumber { get; set; }
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "type")]
        public Type Type { get; set; }
        [XmlElement(ElementName = "state")]
        public State State { get; set; }
        [XmlElement(ElementName = "city")]
        public City City { get; set; }
        [XmlElement(ElementName = "mainStreet")]
        public string MainStreet { get; set; }
        [XmlElement(ElementName = "alley")]
        public string Alley { get; set; }
        [XmlElement(ElementName = "plaque")]
        public string Plaque { get; set; }
        [XmlElement(ElementName = "floor")]
        public string Floor { get; set; }
        [XmlElement(ElementName = "unit")]
        public string Unit { get; set; }
        [XmlElement(ElementName = "fax")]
        public string Fax { get; set; }
    }

    [XmlRoot(ElementName = "addresses")]
    public class Addresses
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedAddress")]
        public List<SharedAddress> SharedAddress { get; set; }
    }

    [XmlRoot(ElementName = "handler")]
    public class Handler
    {
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "signature")]
    public class Signature
    {
        [XmlElement(ElementName = "interface")]
        public List<string> Interface { get; set; }
        [XmlElement(ElementName = "handler")]
        public Handler Handler { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.customer.serviceobjects.SharedSignature")]
    public class SharedSignature
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "signature")]
        public Signature Signature { get; set; }
        [XmlElement(ElementName = "active")]
        public string Active { get; set; }
        [XmlElement(ElementName = "type")]
        public Type Type { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "toDate")]
        public string ToDate { get; set; }
    }

    [XmlRoot(ElementName = "signatures")]
    public class Signatures
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedSignature")]
        public List<SharedSignature> SharedSignature { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.customer.serviceobjects.SharedJob")]
    public class SharedJob
    {
        [XmlElement(ElementName = "type")]
        public Type Type { get; set; }
        [XmlElement(ElementName = "jobId")]
        public string JobId { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "jobs")]
    public class Jobs
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedJob")]
        public SharedJob SharedJob { get; set; }
    }

    [XmlRoot(ElementName = "commerceCard")]
    public class CommerceCard
    {
        [XmlElement(ElementName = "cardNumber")]
        public string CardNumber { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "expiryDate")]
        public string ExpiryDate { get; set; }
    }

    [XmlRoot(ElementName = "serialType")]
    public class SerialType
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "category")]
        public Category Category { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "person")]
    public class Person
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "birthCertificateNumber")]
        public string BirthCertificateNumber { get; set; }
        [XmlElement(ElementName = "birthCertificateSerialNumber")]
        public string BirthCertificateSerialNumber { get; set; }
        [XmlElement(ElementName = "serialType")]
        public SerialType SerialType { get; set; }
        [XmlElement(ElementName = "registerZoneNumber")]
        public string RegisterZoneNumber { get; set; }
    }

    [XmlRoot(ElementName = "homeAddresses")]
    public class HomeAddresses
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedAddress")]
        public List<SharedAddress> SharedAddress { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.customer.serviceobjects.SharedCustomer")]
    public class SharedCustomer
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "fatherNameOrCompanyType")]
        public string FatherNameOrCompanyType { get; set; }
        [XmlElement(ElementName = "certificateNumberOrRegisterationNumber")]
        public string CertificateNumberOrRegisterationNumber { get; set; }
        [XmlElement(ElementName = "certificateSerialOrRegisterationSerial")]
        public string CertificateSerialOrRegisterationSerial { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "registerLocationCode")]
        public string RegisterLocationCode { get; set; }
        [XmlElement(ElementName = "birthDateOrRegisterDate")]
        public string BirthDateOrRegisterDate { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "nationalityCode")]
        public string NationalityCode { get; set; }
        [XmlElement(ElementName = "nationalityId")]
        public string NationalityId { get; set; }
        [XmlElement(ElementName = "addresses")]
        public Addresses Addresses { get; set; }
        [XmlElement(ElementName = "signatures")]
        public Signatures Signatures { get; set; }
        [XmlElement(ElementName = "jobs")]
        public Jobs Jobs { get; set; }
        [XmlElement(ElementName = "commerceCard")]
        public CommerceCard CommerceCard { get; set; }
        [XmlElement(ElementName = "person")]
        public Person Person { get; set; }
        [XmlElement(ElementName = "real")]
        public string Real { get; set; }
        [XmlElement(ElementName = "rtitle")]
        public string Rtitle { get; set; }
        [XmlElement(ElementName = "sex")]
        public string Sex { get; set; }
        [XmlElement(ElementName = "relatedCustomers")]
        public string RelatedCustomers { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }
        [XmlElement(ElementName = "mobileNumber")]
        public string MobileNumber { get; set; }
        [XmlElement(ElementName = "homeAddresses")]
        public HomeAddresses HomeAddresses { get; set; }
        [XmlElement(ElementName = "birthLocation")]
        public string BirthLocation { get; set; }
        [XmlElement(ElementName = "birthLocationCode")]
        public string BirthLocationCode { get; set; }
        [XmlElement(ElementName = "isInstitution")]
        public string IsInstitution { get; set; }
        [XmlElement(ElementName = "shahabServiceCode")]
        public string ShahabServiceCode { get; set; }
        [XmlElement(ElementName = "liveStatus")]
        public bool LiveStatus { get; set; }
        [XmlElement(ElementName = "notRegistered")]
        public string NotRegistered { get; set; }
        [XmlElement(ElementName = "levelTitle")]
        public string LevelTitle { get; set; }
        [XmlElement(ElementName = "levelStatus")]
        public string LevelStatus { get; set; }
        [XmlElement(ElementName = "levelCustomerType")]
        public string LevelCustomerType { get; set; }
        [XmlElement(ElementName = "nationalCodeSerialNumber")]
        public string NationalCodeSerialNumber { get; set; }
        [XmlElement(ElementName = "checkActivityStatus")]
        public string CheckActivityStatus { get; set; }
        [XmlElement(ElementName = "specialReal")]
        public string SpecialReal { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "institution")]
        public string Institution { get; set; }
        [XmlElement(ElementName = "advertisementNumber")]
        public string AdvertisementNumber { get; set; }
        [XmlElement(ElementName = "advertisementDate")]
        public string AdvertisementDate { get; set; }
        [XmlElement(ElementName = "officialPaperDate")]
        public string OfficialPaperDate { get; set; }
        [XmlElement(ElementName = "officialPaperNumber")]
        public string OfficialPaperNumber { get; set; }
        [XmlElement(ElementName = "enable")]
        public string Enable { get; set; }
        [XmlElement(ElementName = "workAddresses")]
        public WorkAddresses WorkAddresses { get; set; }
        [XmlElement(ElementName = "practitionerCount")]
        public string PractitionerCount { get; set; }
        [XmlElement(ElementName = "registerUnitName")]
        public string RegisterUnitName { get; set; }
        [XmlElement(ElementName = "registerCountryName")]
        public string RegisterCountryName { get; set; }
        [XmlElement(ElementName = "registerCountryId")]
        public string RegisterCountryId { get; set; }
        [XmlElement(ElementName = "registerCountryCode")]
        public string RegisterCountryCode { get; set; }
        [XmlElement(ElementName = "surname")]
        public string Surname { get; set; }
        [XmlElement(ElementName = "economicalCode")]
        public string EconomicalCode { get; set; }
        [XmlElement(ElementName = "growthOrder")]
        public string GrowthOrder { get; set; }
        [XmlElement(ElementName = "birthCountry")]
        public string BirthCountry { get;  set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
    }

    [XmlRoot(ElementName = "workAddresses")]
    public class WorkAddresses
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedAddress")]
        public List<SharedAddress> SharedAddress { get; set; }
    }

    [XmlRoot(ElementName = "sharedCustomers")]
    public class SharedCustomers
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedCustomer")]
        public List<SharedCustomer> SharedCustomer { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.newibaninquiry.Message03")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "codeType")]
        public string CodeType { get; set; }
        [XmlElement(ElementName = "inquiryValid")]
        public bool InquiryValid { get; set; }
        [XmlElement(ElementName = "inquiryList")]
        public InquiryList InquiryList { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "accountStatus")]
        public string AccountStatus { get; set; }
        [XmlElement(ElementName = "paymentCode")]
        public string PaymentCode { get; set; }
        [XmlElement(ElementName = "paymentCodeValid")]
        public bool PaymentCodeValid { get; set; }
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "sharedCustomers")]
        public SharedCustomers SharedCustomers { get; set; }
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
        [XmlElement(ElementName = "accountComment")]
        public string AccountComment { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
    }
}