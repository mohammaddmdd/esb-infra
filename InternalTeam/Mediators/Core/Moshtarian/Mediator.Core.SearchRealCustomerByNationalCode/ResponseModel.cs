using Mediator.Core.SearchRealCustomerByNationalCode;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.SearchRealCustomerByNationalCode
{

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO")]
    public class GeneralResponseModel
    {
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

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO")]
    public class CustomerResponseModel : GeneralResponseModel
    {
        [XmlElement(ElementName = "searchCustomerVOs")]
        public SearchCustomerVOs SearchCustomerVOs { get; set; }
    }

    [XmlRoot(ElementName = "searchCustomerVOs")]
    public class SearchCustomerVOs
    {
        //legal
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "customerId")]
        public string CustomerId { get; set; }
        [XmlElement(ElementName = "nameDescPe")]
        public string NameDescPe { get; set; }
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; }
        [XmlElement(ElementName = "registerDate")]
        public string RegisterDate { get; set; }
        [XmlElement(ElementName = "registerNumber")]
        public string RegisterNumber { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "validateCustomer")]
        public string ValidateCustomer { get; set; }
        [XmlElement(ElementName = "companyType")]
        public string CompanyType { get; set; }
        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; }
        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; }
        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; }
        [XmlElement(ElementName = "cid")]
        public string Cid { get; set; }
        [XmlElement(ElementName = "approveDate")]
        public string ApproveDate { get; set; }
        [XmlElement(ElementName = "approveType")]
        public string ApproveType { get; set; }
        [XmlElement(ElementName = "customerSegmentCode")]
        public string CustomerSegmentCode { get; set; }
        [XmlElement(ElementName = "customerSegmentValue")]
        public string CustomerSegmentValue { get; set; }
        [XmlElement(ElementName = "customerActivityTypeCode")]
        public string CustomerActivityTypeCode { get; set; }
        [XmlElement(ElementName = "customerActivityTypeValue")]
        public string CustomerActivityTypeValue { get; set; }
        [XmlElement(ElementName = "customerZoneActivityValue")]
        public string CustomerZoneActivityValue { get; set; }
        [XmlElement(ElementName = "customerZoneActivityCode")]
        public string CustomerZoneActivityCode { get; set; }
        [XmlElement(ElementName = "stockStatusValue")]
        public string StockStatusValue { get; set; }
        [XmlElement(ElementName = "registerLocationCode")]
        public string RegisterLocationCode { get; set; }
        [XmlElement(ElementName = "assets")]
        public string Assets { get; set; }
        [XmlElement(ElementName = "economicalSectionName")]
        public string EconomicalSectionName { get; set; }
        [XmlElement(ElementName = "economicalSectionCode")]
        public string EconomicalSectionCode { get; set; }
        [XmlElement(ElementName = "economicalCode")]
        public string EconomicalCode { get; set; }
        [XmlElement(ElementName = "legalOwnerShipCode")]
        public string LegalOwnerShipCode { get; set; }
        [XmlElement(ElementName = "legalOwnerShipValue")]
        public string LegalOwnerShipValue { get; set; }
        [XmlElement(ElementName = "foundationNames")]
        public string FoundationNames { get; set; }
        [XmlElement(ElementName = "activityStatusCode")]
        public string ActivityStatusCode { get; set; }
        [XmlElement(ElementName = "activityStatusName")]
        public string ActivityStatusName { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }
        [XmlElement(ElementName = "createTime")]
        public string CreateTime { get; set; }
        [XmlElement(ElementName = "registerCountryIso")]
        public string RegisterCountryIso { get; set; }
        [XmlElement(ElementName = "nationalityName")]
        public string NationalityName { get; set; }
        [XmlElement(ElementName = "registerCountryName")]
        public string RegisterCountryName { get; set; }
        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }
        [XmlElement(ElementName = "invalidActivityReason")]
        public string InvalidActivityReason { get; set; }
        [XmlElement(ElementName = "cellphoneNumber")]
        public string CellphoneNumber { get; set; }
        [XmlElement(ElementName = "shahab")]
        public string Shahab { get; set; }
        [XmlElement(ElementName = "shahabServiceStatusCode")]
        public string ShahabServiceStatusCode { get; set; }
        [XmlElement(ElementName = "shahabServiceStatusValue")]
        public string ShahabServiceStatusValue { get; set; }
        [XmlElement(ElementName = "birthCountryCode")]
        public string BirthCountryCode { get; set; }
        [XmlElement(ElementName = "birthCountryName")]
        public string BirthCountryName { get; set; }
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
        [XmlElement(ElementName = "class")]
        public string Class { get; set; }
        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
        [XmlElement(ElementName = "createChannel")]
        public string CreateChannel { get; set; }
        [XmlElement(ElementName = "updateChannel")]
        public string UpdateChannel { get; set; }

        [XmlElement(ElementName = "companyActivity")]
        public string CompanyActivity { get; set; }
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
        //freal
        [XmlElement(ElementName = "birthCityName")]
        public string BirthCityName { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "deathStatus")]
        public string DeathStatus { get; set; }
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
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "birthCountry")]
        public string BirthCountry { get; set; }
        [XmlElement(ElementName = "latinFirstName")]
        public string LatinFirstName { get; set; }
        [XmlElement(ElementName = "latinLastName")]
        public string LatinLastName { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "residentialStatusCode")]
        public string ResidentialStatusCode { get; set; }
        [XmlElement(ElementName = "residentialStatusValue")]
        public string ResidentialStatusValue { get; set; }
        [XmlElement(ElementName = "isVerifiedCellPhoneNumber")]
        public string IsVerifiedCellPhoneNumber { get; set; }
        [XmlElement(ElementName = "customerGroup")]
        public string CustomerGroup { get; set; }
        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }
        [XmlElement(ElementName = "isPolitical")]
        public string IsPolitical { get; set; }
        [XmlElement(ElementName = "universalId")]
        public string UniversalId { get; set; }
        [XmlElement(ElementName = "identificationDocumentExpirationDate")]
        public string IdentificationDocumentExpirationDate { get; set; }
        [XmlElement(ElementName = "identificationDocumentNumber")]
        public string IdentificationDocumentNumber { get; set; }
        [XmlElement(ElementName = "identificationDocumentType")]
        public string IdentificationDocumentType { get; set; }
        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }
        [XmlElement(ElementName = "seriNumber")]
        public string SeriNumber { get; set; }
        [XmlElement(ElementName = "identificationDocumentIssueDate")]
        public string IdentificationDocumentIssueDate { get; set; }

        //real
        [XmlElement(ElementName = "registerCountry")]
        public string RegisterCountry { get; set; }
        [XmlElement(ElementName = "birthCityCode")]
        public string BirthCityCode { get; set; }
        [XmlElement(ElementName = "degreeType")]
        public string DegreeType { get; set; }
        [XmlElement(ElementName = "marriageType")]
        public string MarriageType { get; set; }
        [XmlElement(ElementName = "birthCertificateSerialNumber")]
        public string BirthCertificateSerialNumber { get; set; }
        [XmlElement(ElementName = "deathDate")]
        public string DeathDate { get; set; }
        [XmlElement(ElementName = "marriageDate")]
        public string MarriageDate { get; set; }

        //New
        [XmlElement(ElementName = "isSecondary")]
        public string IsSecondary { get; set; }
        [XmlElement(ElementName = "birthCertificateIssueDate")]
        public string BirthCertificateIssueDate { get; set; }
        [XmlElement(ElementName = "serialTypeCode")]
        public string SerialTypeCode { get; set; }
        [XmlElement(ElementName = "serialTypeValue")]
        public string SerialTypeValue { get; set; }
        [XmlElement(ElementName = "liveStatus")]
        public string LiveStatus { get; set; }
        [XmlElement(ElementName = "jobVOForServices")]
        public JobVOForServices JobInfo { get; set; }
        [XmlElement(ElementName = "clubRankVO")]
        public ClubRank ClubRank { get; set; }
        [XmlElement(ElementName = "searchLegalActivityTypeVO")]
        public ActivityType ActivityType { get; set; }
        [XmlElement(ElementName = "identificationDocInfoVOS")]
        public IdentificationDocInfoVOS IdentificationDocInfo { get; set; }
        [XmlElement(ElementName = "registerValue")]
        public string RegisterValue { get; set; }
        [XmlElement(ElementName = "registerCode")]
        public string RegisterCode { get; set; }
        [XmlElement(ElementName = "realLatinInfoVO")]
        public RealLatinInfo RealLatinInfo { get; set; }
        [XmlElement(ElementName = "legalLatinInfoVO")]
        public LegalLatinInfo LegalLatinInfo { get; set; }

        [XmlElement(ElementName = "addressEsbVOList")]
        public AddressEsbVoList AddressEsbVoList { get; set; }
    }
    [XmlRoot(ElementName = "legalLatinInfoVO")]
    public class LegalLatinInfo
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
    }
    [XmlRoot(ElementName = "searchLegalActivityTypeVO")]
    public class ActivityType
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
    }
    [XmlRoot(ElementName = "realLatinInfoVO")]
    public class RealLatinInfo
    {
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "passportNumber")]
        public string PassportNumber { get; set; }
        [XmlElement(ElementName = "motherName")]
        public string MotherName { get; set; }
        [XmlElement(ElementName = "grandFatherName")]
        public string GrandFatherName { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoVO")]
    public class IdentificationDocInfoVO
    {
        [XmlElement(ElementName = "identificationDocInfoId")]
        public string IdentificationDocInfoId { get; set; }
        [XmlElement(ElementName = "identificationDocsType")]
        public string IdentificationDocsType { get; set; }
        [XmlElement(ElementName = "identificationDocsTypeValue")]
        public string IdentificationDocsTypeValue { get; set; }
        [XmlElement(ElementName = "identificationDocsTypeCode")]
        public string IdentificationDocsTypeCode { get; set; }
    }

    [XmlRoot(ElementName = "identificationDocInfoVOS")]
    public class IdentificationDocInfoVOS
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoVO")]
        public List<IdentificationDocInfoVO> IdentificationDocInfoVO { get; set; }
    }


    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.JobVOForService")]
    public class JobInfo
    {
        [XmlElement(ElementName = "jobTypeValue")]
        public string JobTypeValue { get; set; }
        [XmlElement(ElementName = "jobTypeCode")]
        public string JobTypeCode { get; set; }
        [XmlElement(ElementName = "jobStatusValue")]
        public string JobStatusValue { get; set; }
        [XmlElement(ElementName = "jobStatusCode")]
        public string JobStatusCode { get; set; }
        [XmlElement(ElementName = "jobDescription")]
        public string JobDescription { get; set; }
    }

    [XmlRoot(ElementName = "jobVOForServices")]
    public class JobVOForServices
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.JobVOForService")]
        public List<JobInfo> JobInfoList { get; set; }
    }
    [XmlRoot(ElementName = "clubRankVO")]
    public class ClubRank
    {
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "addressEsbVOList")]
    public class AddressEsbVoList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
        public List<SearchCustomerAddressEsbVo> SearchCustomerAddressEsbVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerAddressEsbVO")]
    public class SearchCustomerAddressEsbVo
    {
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; }
        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }
        [XmlElement(ElementName = "provinceCode")]
        public string ProvinceCode { get; set; }
        [XmlElement(ElementName = "eparchyCode")]
        public string EparchyCode { get; set; }
        [XmlElement(ElementName = "cityName")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "addressType")]
        public string AddressType { get; set; }
        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
        [XmlElement(ElementName = "createChannel")]
        public string CreateChannel { get; set; }
        [XmlElement(ElementName = "updateChannel")]
        public string UpdateChannel { get; set; }
    }
}
