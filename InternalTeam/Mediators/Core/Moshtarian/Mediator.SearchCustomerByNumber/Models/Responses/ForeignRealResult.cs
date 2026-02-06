using Mediator.SearchCustomerByNumber.Models.BaseResponses;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.Responses
{

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot("com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO", Namespace = "", IsNullable = false)]
    public partial class ForeignRealCustomerResultVO : GeneralVO
    {
        public ForeignRealCustomerVOs searchCustomerVOs { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class ForeignRealCustomerVOs : GeneralVO
    {
        public string isVerifiedCellPhoneNumber { get; set; }
        public string birthDate { get; set; }
        public string customerId { get; set; }
        public string fatherName { get; set; }
        public string firstName { get; set; }
        public string genderType { get; set; }
        public string lastName { get; set; }
        public string nationalCode { get; set; }
        public string birthCountry { get; set; }
        public string validateCustomer { get; set; }
        public string nationality { get; set; }
        public string identificationDocumentNumber { get; set; }
        public string identificationDocumentType { get; set; }
        public string address { get; set; }
        public string addressType { get; set; }
        public string updateChannel { get; set; }
        public string createChannel { get; set; }
        public string email { get; set; }
        public string postCode { get; set; }
        public string eparchyCode { get; set; }
        public string provinceCode { get; set; }
        public string cid { get; set; }
        public string approveDate { get; set; }
        public string approveType { get; set; }
        public string createBranchCode { get; set; }
        public string createDate { get; set; }

        [XmlElement(ElementName = "createTime")]
        public string CreateTime { get; set; }

        [XmlElement(ElementName = "liveStatus")]
        public string LiveStatus { get; set; }

        public string customerType { get; set; }
        public string cellphoneNumber { get; set; }
        public string shahab { get; set; }
        public string requestId { get; set; }
        public string birthCityName { get; set; }
        public string cityName { get; set; }
        public string universalId { get; set; }
        public string cellphoneNo { get; set; }
        public string birthCertificateNumber { get; set; }
        public string deathStatus { get; set; }

        public string birthCertificateSerialNumber { get; set; }
        [XmlElement(ElementName = "isSecondary")]
        public string IsSecondary { get; set; }
        [XmlElement(ElementName = "addressEsbVOList")]
        public ForeignRealAddressEsbVoList AddressEsbVoList { get; set; }

        [XmlElement(ElementName = "growthOrder")]
        public string GrowthOrder { get; set; }

        [XmlElement(ElementName = "residentialStatusValue")]
        public string ResidentialStatusValue { get; set; }

        [XmlElement(ElementName = "residentialStatusCode")]
        public string ResidentialStatusCode { get; set; }

        [XmlElement(ElementName = "registerCountryName")]
        public string RegisterCountryName { get; set; }

        [XmlElement(ElementName = "registerCountryIso")]
        public string RegisterCountryIso { get; set; }

        [XmlElement(ElementName = "degreeType")]
        public string DegreeType { get; set; }

        [XmlElement(ElementName = "marriageDate")]
        public string MarriageDate { get; set; }

        [XmlElement(ElementName = "birthCountryName")]
        public string BirthCountryName { get; set; }

        [XmlElement(ElementName = "latinFirstName")]
        public string LatinFirstName { get; set; }

        [XmlElement(ElementName = "latinLastName")]
        public string LatinLastName { get; set; }

        [XmlElement(ElementName = "identificationDocumentExpirationDate")]
        public string IdentificationDocumentExpirationDate { get; set; }

        [XmlElement(ElementName = "identificationDocumentIssueDate")]
        public string IdentificationDocumentIssueDate { get; set; }

        [XmlElement(ElementName = "jobVOForServices")]
        public JobVOForServices JobVOForServices { get; set; }
        [XmlElement(ElementName = "clubRankVO")]
        public ClubRank ClubRankVO { get; set; }

        [XmlElement(ElementName = "realLatinInfoVO")]
        public RealLatinInfoVO RealLatinInfo { get; set; }

        [XmlElement(ElementName = "identificationDocInfoVOS")]
        public IdentificationDocInfos IdentificationDocInfos { get; set; }

        [XmlElement(ElementName = "invalidActivityReason")]
        public string InvalidActivityReason { get; set; }

        [XmlElement(ElementName = "customerGroup")]
        public string CustomerGroup { get; set; }

        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }

        [XmlElement(ElementName = "shahabServiceStatusCode")]
        public string ShahabServiceStatusCode { get; set; }

        [XmlElement(ElementName = "shahabServiceStatusValue")]
        public string ShahabServiceStatusValue { get; set; }

        [XmlElement(ElementName = "nationalityName")]
        public string NationalityName { get; set; }

        [XmlElement(ElementName = "isPolitical")]
        public bool? IsPolitical { get; set; }

        [XmlElement(ElementName = "identificationNumber")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "birthCityCode")]
        public string BirthCityCode { get; set; }

        [XmlElement(ElementName = "deathDate")]
        public string DeathDate { get; set; }

        [XmlElement(ElementName = "marriageType")]
        public string MarriageType { get; set; }

        [XmlElement(ElementName = "registerValue")]
        public string RegisterValue { get; set; }

        [XmlElement(ElementName = "registerCode")]
        public string RegisterCode { get; set; }

        [XmlElement(ElementName = "serialTypeCode")]
        public string SerialTypeCode { get; set; }

        [XmlElement(ElementName = "serialTypeValue")]
        public string SerialTypeValue { get; set; }

        [XmlElement(ElementName = "birthCertificateIssueDate")]
        public string BirthCertificateIssueDate { get; set; }

        [XmlElement(ElementName = "registerNumber")]
        public string RegisterNumber { get; set; }
    }

    [XmlRoot(ElementName = "addressEsbVOList")]
    public class ForeignRealAddressEsbVoList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
        public List<SearchForeignRealCustomerAddressEsbVo> SearchCustomerAddressEsbVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
    public class SearchForeignRealCustomerAddressEsbVo
    {
        [XmlElement(ElementName = "address")]
        public string Address { get; set; } = string.Empty;

        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; } = string.Empty;

        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; } = string.Empty;

        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; } = string.Empty;

        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; } = string.Empty;

        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; } = string.Empty;

        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; } = string.Empty;

        [XmlElement(ElementName = "updateChannel")]
        public string UpdateChannel { get; set; } = string.Empty;

        [XmlElement(ElementName = "createChannel")]
        public string CreateChannel { get; set; } = string.Empty;

        [XmlElement(ElementName = "email")]
        public string Email { get; set; } = string.Empty;
    }
}