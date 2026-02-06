using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchCustomerByNationalCodeForRisk.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
    public class SearchCustomerAddressEsbVO
    {
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; }
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; }
        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; }
        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; }
        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
        [XmlElement(ElementName = "createChannel")]
        public string CreateChannel { get; set; }
        [XmlElement(ElementName = "updateChannel")]
        public string UpdateChannel { get; set; }

    }

    [XmlRoot(ElementName = "addressEsbVOList")]
    public class AddressEsbVOList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
        public List<SearchCustomerAddressEsbVO> SearchCustomerAddressEsbVO { get; set; }
    }

    [XmlRoot(ElementName = "instituteTypeVO")]
    public class InstituteTypeVO
    {
        [XmlElement(ElementName = "instituteTypeId")]
        public string InstituteTypeId { get; set; }
        [XmlElement(ElementName = "instituteTypeName")]
        public string InstituteTypeName { get; set; }
    }

    [XmlRoot(ElementName = "customerActivityVO")]
    public class CustomerActivityVO
    {
        [XmlElement(ElementName = "activityLevelValue")]
        public string ActivityLevelValue { get; set; }
        [XmlElement(ElementName = "activityLevelFIU")]
        public string ActivityLevelFIU { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerJobVo")]
    public class SearchCustomerJobVo
    {
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "typeId")]
        public string TypeId { get; set; }
        [XmlElement(ElementName = "jobTypeStatus")]
        public string JobTypeStatus { get; set; }
    }

    [XmlRoot(ElementName = "searchCustomerJobVos")]
    public class SearchCustomerJobVos
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerJobVo")]
        public SearchCustomerJobVo SearchCustomerJobVo { get; set; }
    }

    [XmlRoot(ElementName = "searchLegalActivityTypeVO")]
    public class SearchLegalActivityTypeVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
    }

    [XmlRoot(ElementName = "searchCustomerVOs")]
    public class SearchCustomerVOs
    {
        [XmlElement(ElementName = "birthCityCode")]
        public string BirthCityCode { get; set; }
        [XmlElement(ElementName = "birthCityName")]
        public string BirthCityName { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "customerId")]
        public string CustomerId { get; set; }
        [XmlElement(ElementName = "nameDescPe")]
        public string NameDescPe { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "registerCountry")]
        public string RegisterCountry { get; set; }
        [XmlElement(ElementName = "registerCountryIso")]
        public string RegisterCountryIso { get; set; }
        [XmlElement(ElementName = "deathStatus")]
        public string DeathStatus { get; set; }
        [XmlElement(ElementName = "degreeType")]
        public string DegreeType { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "genderType")]
        public string GenderType { get; set; }
        [XmlElement(ElementName = "identificationNumber")]
        public string IdentificationNumber { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "marriageType")]
        public string MarriageType { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "birthCountry")]
        public string BirthCountry { get; set; }
        [XmlElement(ElementName = "birthCountryName")]
        public string BirthCountryName { get; set; }
        [XmlElement(ElementName = "birthCertificateSerialNumber")]
        public string BirthCertificateSerialNumber { get; set; }
        [XmlElement(ElementName = "validateCustomer")]
        public string ValidateCustomer { get; set; }
        [XmlElement(ElementName = "latinFirstName")]
        public string LatinFirstName { get; set; }
        [XmlElement(ElementName = "latinLastName")]
        public string LatinLastName { get; set; }
        [XmlElement(ElementName = "birthCertificateIssueDate")]
        public string BirthCertificateIssueDate { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "universalId")]
        public string UniversalId { get; set; }
        [XmlElement(ElementName = "companyActivity")]
        public string CompanyActivity { get; set; }
        [XmlElement(ElementName = "companyType")]
        public string CompanyType { get; set; }
        [XmlElement(ElementName = "stockStatusValue")]
        public string StockStatusValue { get; set; }
        [XmlElement(ElementName = "identificationDocumentExpirationDate")]
        public string IdentificationDocumentExpirationDate { get; set; }
        [XmlElement(ElementName = "identificationDocumentIssueDate")]
        public string IdentificationDocumentIssueDate { get; set; }
        [XmlElement(ElementName = "identificationDocumentNumber")]
        public string IdentificationDocumentNumber { get; set; }
        [XmlElement(ElementName = "identificationDocumentType")]
        public string IdentificationDocumentType { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; }
        [XmlElement(ElementName = "registerDate")]
        public string RegisterDate { get; set; }
        [XmlElement(ElementName = "registerNumber")]
        public string RegisterNumber { get; set; }
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; }
        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; }
        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; }
        [XmlElement(ElementName = "createChannel")]
        public string CreateChannel { get; set; }
        [XmlElement(ElementName = "updateChannel")]
        public string UpdateChannel { get; set; }
        [XmlElement(ElementName = "nationalityName")]
        public string NationalityName { get; set; }
        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }
        [XmlElement(ElementName = "seriNumber")]
        public string SeriNumber { get; set; }
        [XmlElement(ElementName = "isSecondary")]
        public string IsSecondary { get; set; }
        [XmlElement(ElementName = "geographicalAreaOfServiceProvisionValue")]
        public string GeographicalAreaOfServiceProvisionValue { get; set; }
        [XmlElement(ElementName = "geographicalAreaOfServiceProvisionCode")]
        public string GeographicalAreaOfServiceProvisionCode { get; set; }
        [XmlElement(ElementName = "addressEsbVOList")]
        public AddressEsbVOList AddressEsbVOList { get; set; }
        [XmlElement(ElementName = "registerLocationCode")]
        public string RegisterLocationCode { get; set; }
        [XmlElement(ElementName = "registeredCapital")]
        public string RegisteredCapital { get; set; }
        [XmlElement(ElementName = "registerCountryName")]
        public string RegisterCountryName { get; set; }
        [XmlElement(ElementName = "instituteTypeVO")]
        public InstituteTypeVO InstituteTypeVO { get; set; }
        [XmlElement(ElementName = "searchCustomerJobVos")]
        public SearchCustomerJobVos SearchCustomerJobVos { get; set; }
        [XmlElement(ElementName = "growthOrder")]
        public string GrowthOrder { get; set; }
        [XmlElement(ElementName = "cid")]
        public string Cid { get; set; }
        [XmlElement(ElementName = "approveDate")]
        public string ApproveDate { get; set; }
        [XmlElement(ElementName = "approveType")]
        public string ApproveType { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }
        [XmlElement(ElementName = "createTime")]
        public string CreateTime { get; set; }
        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }
        [XmlElement(ElementName = "cellphoneNumber")]
        public string CellphoneNumber { get; set; }
        [XmlElement(ElementName = "marriageDate")]
        public string MarriageDate { get; set; }
        [XmlElement(ElementName = "deathDate")]
        public string DeathDate { get; set; }
        [XmlElement(ElementName = "isPolitical")]
        public string IsPolitical { get; set; }
        [XmlElement(ElementName = "shahab")]
        public string Shahab { get; set; }
        [XmlElement(ElementName = "stockCode")]
        public string StockCode { get; set; }
        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }
        [XmlElement(ElementName = "customerActivityVO")]
        public CustomerActivityVO CustomerActivityVO { get; set; }
        [XmlElement(ElementName = "searchLegalActivityTypeVO")]
        public SearchLegalActivityTypeVO SearchLegalActivityTypeVO { get; set; }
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
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "searchCustomerVOs")]
        public SearchCustomerVOs SearchCustomerVOs { get; set; }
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
