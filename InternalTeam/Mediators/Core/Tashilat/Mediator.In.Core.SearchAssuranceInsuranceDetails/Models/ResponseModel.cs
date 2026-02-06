using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchAssuranceInsuranceDetails.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.assurance.TypeAttributeVO")]
    public class TypeAttributeVO
    {
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "typeAttributeVOList")]
    public class TypeAttributeVOList
    {
        [XmlElement(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.assurance.TypeAttributeVO")]
        public List<TypeAttributeVO> TypeAttributeVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.assurance.InsuranceDetailsServiceVO")]
    public class InsuranceDetailsServiceVO
    {
        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "nationality")]
        public bool Nationality { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "certificateSerialOrRegistrationSerial")]
        public string CertificateSerialOrRegistrationSerial { get; set; }
        [XmlElement(ElementName = "placeOfIssue")]
        public string PlaceOfIssue { get; set; }
        [XmlElement(ElementName = "genderType")]
        public string GenderType { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "telephoneNumber")]
        public string TelephoneNumber { get; set; }
        [XmlElement(ElementName = "mobileNumber")]
        public string MobileNumber { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "birthCertificateId")]
        public string BirthCertificateId { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "nationalsIdentity")]
        public string NationalsIdentity { get; set; }
        [XmlElement(ElementName = "propertyPostalCode")]
        public string PropertyPostalCode { get; set; }
        [XmlElement(ElementName = "insuranceEndDate")]
        public string InsuranceEndDate { get; set; }
        [XmlElement(ElementName = "receiptDate")]
        public string ReceiptDate { get; set; }
        [XmlElement(ElementName = "insuranceFee")]
        public string InsuranceFee { get; set; }
        [XmlElement(ElementName = "capital")]
        public string Capital { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "receiptNumber")]
        public string ReceiptNumber { get; set; }
        [XmlElement(ElementName = "insuranceCity")]
        public string InsuranceCity { get; set; }
        [XmlElement(ElementName = "propertyAddress")]
        public string PropertyAddress { get; set; }
        [XmlElement(ElementName = "typeAttributeVOList")]
        public TypeAttributeVOList TypeAttributeVOList { get; set; }
        [XmlElement(ElementName = "insuranceStartDate")]
        public string InsuranceStartDate { get; set; }
        [XmlElement(ElementName = "businessCode")]
        public string BusinessCode { get; set; }
    }

    [XmlRoot(ElementName = "insuranceDetailsServiceVOList")]
    public class InsuranceDetailsServiceVOList
    {
        [XmlElement(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.assurance.InsuranceDetailsServiceVO")]
        public List<InsuranceDetailsServiceVO> InsuranceDetailsServiceVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.assurance.InsuranceDetailsServiceInfoVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "insuranceDetailsServiceVOList")]
        public InsuranceDetailsServiceVOList InsuranceDetailsServiceVOList { get; set; }
    }
}

