using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetCustomerAccountList.Models
{
    [XmlRoot(ElementName = "accountType")]
    public class AccountType
    {
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "treeRoot")]
        public string TreeRoot { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

    }

    [XmlRoot(ElementName = "accountStatus")]
    public class AccountStatus
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountOwnershipType")]
    public class AccountOwnershipType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountCustomerTypeVO")]
    public class AccountCustomerTypeVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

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

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
    public class SearchEsbRealCustomerVO
    {
        [XmlElement(ElementName = "birthCityCode")]
        public string BirthCityCode { get; set; }
        [XmlElement(ElementName = "birthCityName")]
        public string BirthCityName { get; set; }
        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }
        [XmlElement(ElementName = "customerId")]
        public string CustomerId { get; set; }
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
        [XmlElement(ElementName = "birthCertificateSerialNumber")]
        public string BirthCertificateSerialNumber { get; set; }
        [XmlElement(ElementName = "validateCustomer")]
        public string ValidateCustomer { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }
        [XmlElement(ElementName = "seriNumber")]
        public string SeriNumber { get; set; }
        [XmlElement(ElementName = "isSecondary")]
        public string IsSecondary { get; set; }
        [XmlElement(ElementName = "addressEsbVOList")]
        public AddressEsbVOList AddressEsbVOList { get; set; }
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
        [XmlElement(ElementName = "shahab")]
        public string Shahab { get; set; }
        [XmlElement(ElementName = "isVerifiedCellPhoneNumber")]
        public string IsVerifiedCellPhoneNumber { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
        [XmlElement(ElementName = "marriageDate")]
        public string MarriageDate { get; set; }
        [XmlElement(ElementName = "birthCountry")]
        public string BirthCountry { get; set; }
        [XmlElement(ElementName = "birthCountryName")]
        public string BirthCountryName { get; set; }
        [XmlElement(ElementName = "universalId")]
        public string UniversalId { get; set; }
        [XmlElement(ElementName = "identificationDocumentExpirationDate")]
        public string IdentificationDocumentExpirationDate { get; set; }
        [XmlElement(ElementName = "identificationDocumentIssueDate")]
        public string IdentificationDocumentIssueDate { get; set; }
        [XmlElement(ElementName = "identificationDocumentNumber")]
        public string IdentificationDocumentNumber { get; set; }
        [XmlElement(ElementName = "identificationDocumentType")]
        public string IdentificationDocumentType { get; set; }
        [XmlElement(ElementName = "deathDate")]
        public string DeathDate { get; set; }
        [XmlElement(ElementName = "birthCertificateIssueDate")]
        public string BirthCertificateIssueDate { get; set; }
        [XmlElement(ElementName = "customerGroup")]
        public string CustomerGroup { get; set; }
        [XmlElement(ElementName = "shahabServiceStatusCode")]
        public string ShahabServiceStatusCode { get; set; }
        [XmlElement(ElementName = "shahabServiceStatusValue")]
        public string ShahabServiceStatusValue { get; set; }
        [XmlElement(ElementName = "isPolitical")]
        public string IsPolitical { get; set; }
        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }
        [XmlElement(ElementName = "nationalityName")]
        public string NationalityName { get; set; }
        [XmlElement(ElementName = "registerCountryName")]
        public string RegisterCountryName { get; set; }
        [XmlElement(ElementName = "registerCountryIso")]
        public string RegisterCountryIso { get; set; }
        [XmlElement(ElementName = "invalidActivityReason")]
        public string InvalidActivityReason { get; set; }
        [XmlElement(ElementName = "customerSegmentCode")]
        public string CustomerSegmentCode { get; set; }
        [XmlElement(ElementName = "customerSegmentValue")]
        public string CustomerSegmentValue { get; set; }
        [XmlElement(ElementName = "customerActivityTypeCode")]
        public string CustomerActivityTypeCode { get; set; }
        [XmlElement(ElementName = "customerZoneActivityValue")]
        public string CustomerZoneActivityValue { get; set; }
        [XmlElement(ElementName = "customerZoneActivityCode")]
        public string CustomerZoneActivityCode { get; set; }
        [XmlElement(ElementName = "customerActivityTypeValue")]
        public string CustomerActivityTypeValue { get; set; }
        [XmlElement(ElementName = "birthCountryCode")]
        public string BirthCountryCode { get; set; }
        [XmlElement(ElementName = "serialTypeCode")]
        public string SerialTypeCode { get; set; }
        [XmlElement(ElementName = "serialTypeValue")]
        public string SerialTypeValue { get; set; }
        [XmlElement(ElementName = "registerValue")]
        public string RegisterValue { get; set; }
        [XmlElement(ElementName = "registerCode")]
        public string RegisterCode { get; set; }
        [XmlElement(ElementName = "liveStatus")]
        public string LiveStatus { get; set; }
        [XmlElement(ElementName = "jobVOForServices")]
        public JobVOForServices JobInfo { get; set; }
        [XmlElement(ElementName = "realLatinInfoVO")]
        public RealLatinInfo RealLatinInfo { get; set; }
        [XmlElement(ElementName = "identificationDocInfoVOS")]
        public IdentificationDocInfoVOS IdentificationDocInfo { get; set; }
        [XmlElement(ElementName = "latinFirstName")]
        public string LatinFirstName { get; set; }
        [XmlElement(ElementName = "latinLastName")]
        public string LatinLastName { get; set; }
        [XmlElement(ElementName = "residentialStatusCode")]
        public string ResidentialStatusCode { get; set; }
        [XmlElement(ElementName = "residentialStatusValue")]
        public string ResidentialStatusValue { get; set; }
    }

    [XmlRoot(ElementName = "identificationDocInfoVOS")]
    public class IdentificationDocInfoVOS
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoVO")]
        public List<IdentificationDocInfoVO> IdentificationDocInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "jobVOForServices")]
    public class JobVOForServices
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.JobVOForService")]
        public List<JobInfo> JobInfoList { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.JobVOForService")]
    public class JobInfo
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "jobTypeValue")]
        public string JobTypeValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "jobTypeCode")]
        public string JobTypeCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "jobStatusValue")]
        public string JobStatusValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "jobStatusCode")]
        public string JobStatusCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "jobDescription")]
        public string JobDescription { get; set; }
    }

    [XmlRoot(ElementName = "customerList")]
    public class CustomerList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<SearchEsbRealCustomerVO> SearchEsbRealCustomerVO { get; set; }

        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<SearchEsbLegalCustomerVO> SearchEsbLegalCustomerVO { get; set; }
    }

    [XmlRoot(ElementName = "AccountHaveSupportType")]
    public class AccountHaveSupportType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "RightOfWithdrawalType")]
    public class RightOfWithdrawalType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
    public class CustomerPortionVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "customerTitle")]
        public string CustomerTitle { get; set; }
        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }
    }

    [XmlRoot(ElementName = "customerPortionVOList")]
    public class CustomerPortionVOList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
        public List<CustomerPortionVO> CustomerPortionVO { get; set; }
    }

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {
        [XmlElement(ElementName = "entry")]
        public Entry Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountVO")]
    public class AccountVO : GeneralVO
    {
        [XmlElement(ElementName = "accNum")]
        public string AccNum { get; set; }

        [XmlElement(ElementName = "accTitle")]
        public string AccTitle { get; set; }

        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }

        [XmlElement(ElementName = "accountType")]
        public AccountType AccountType { get; set; }

        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }

        [XmlElement(ElementName = "accountStatus")]
        public AccountStatus AccountStatus { get; set; }

        [XmlElement(ElementName = "lastChangeDate")]
        public string LastChangeDate { get; set; }

        [XmlElement(ElementName = "actualAmount")]
        public string ActualAmount { get; set; }

        [XmlElement(ElementName = "availableAmount")]
        public string AvailableAmount { get; set; }
        [XmlElement(ElementName = "availableAmountForBlock")]
        public string AvailableAmountForBlock { get; set; }
        [XmlElement(ElementName = "besAmount")]
        public string BesAmount { get; set; }

        [XmlElement(ElementName = "bedAmount")]
        public string BedAmount { get; set; }

        [XmlElement(ElementName = "blockAmount")]
        public string BlockAmount { get; set; }

        [XmlElement(ElementName = "blockDate")]
        public string BlockDate { get; set; }

        [XmlElement(ElementName = "stampCount")]
        public string StampCount { get; set; }

        [XmlElement(ElementName = "signCount")]
        public string SignCount { get; set; }

        [XmlElement(ElementName = "signDescription")]
        public string SignDescription { get; set; }
        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }
        [XmlElement(ElementName = "accountOwnershipType")]
        public AccountOwnershipType AccountOwnershipType { get; set; }

        [XmlElement(ElementName = "accountCustomerTypeVO")]
        public AccountCustomerTypeVO AccountCustomerTypeVO { get; set; }

        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }

        [XmlElement(ElementName = "customerList")]
        public CustomerList CustomerList { get; set; }

        [XmlElement(ElementName = "AccountHaveSupportType")]
        public AccountHaveSupportType AccountHaveSupportType { get; set; }

        [XmlElement(ElementName = "RightOfWithdrawalType")]
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }

        [XmlElement(ElementName = "trusteeBranchCode")]
        public string TrusteeBranchCode { get; set; }

        [XmlElement(ElementName = "customerPortionVOList")]
        public CustomerPortionVOList CustomerPortionVOList { get; set; }

        [XmlElement(ElementName = "errorMessageList")]
        public string ErrorMessageList { get; set; }

        [XmlElement(ElementName = "isRial")]
        public string IsRial { get; set; }
    }

    [XmlRoot(ElementName = "customerAccountList")]
    public class CustomerAccountList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountVO")]
        public List<AccountVO> AccountVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerAccountsVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "customerAccountList")]
        public CustomerAccountList CustomerAccountList { get; set; }
    }

    [XmlRoot(ElementName = "legalLatinInfoVO")]
    public class LegalLatinInfoVO
    {
        [XmlElement(ElementName = "name")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [XmlElement(ElementName = "address")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Address { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO")]
    public class SearchEsbLegalCustomerVO
    {
        [XmlElement(ElementName = "shahabServiceStatusCode")]
        public string ShahabServiceStatusCode { get; set; }
        [XmlElement(ElementName = "shahabServiceStatusValue")]
        public string ShahabServiceStatusValue { get; set; }
        [XmlElement(ElementName = "customerId")]
        public string CustomerId { get; set; }
        [XmlElement(ElementName = "nameDescPe")]
        public string NameDescPe { get; set; }
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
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
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "companyActivity")]
        public string CompanyActivity { get; set; }
        [XmlElement(ElementName = "companyType")]
        public string CompanyType { get; set; }
        [XmlElement(ElementName = "addressEsbVOList")]
        public AddressEsbVOList AddressEsbVOList { get; set; }
        [XmlElement(ElementName = "legalLatinInfoVO")]
        public LegalLatinInfoVO LegalLatinInfoVO { get; set; }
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
        [XmlElement(ElementName = "shahab")]
        public string Shahab { get; set; }
        [XmlElement(ElementName = "isVerifiedCellPhoneNumber")]
        public string IsVerifiedCellPhoneNumber { get; set; }
        [XmlElement(ElementName = "customerGroup")]
        public string CustomerGroup { get; set; }
        [XmlElement(ElementName = "universalId")]
        public string UniversalId { get; set; }
        [XmlElement(ElementName = "isPolitical")]
        public string IsPolitical { get; set; }
        [XmlElement(ElementName = "contactNumber")]
        public string ContactNumber { get; set; }
        [XmlElement(ElementName = "nationalityName")]
        public string NationalityName { get; set; }
        [XmlElement(ElementName = "registerCountryName")]
        public string RegisterCountryName { get; set; }
        [XmlElement(ElementName = "registerCountryIso")]
        public string RegisterCountryIso { get; set; }
        [XmlElement(ElementName = "invalidActivityReason")]
        public string InvalidActivityReason { get; set; }
        [XmlElement(ElementName = "customerSegmentCode")]
        public string CustomerSegmentCode { get; set; }
        [XmlElement(ElementName = "customerSegmentValue")]
        public string CustomerSegmentValue { get; set; }
        [XmlElement(ElementName = "customerActivityTypeCode")]
        public string CustomerActivityTypeCode { get; set; }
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
        [XmlElement(ElementName = "customerActivityTypeValue")]
        public string CustomerActivityTypeValue { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "registerCountry")]
        public string RegisterCountry { get; set; }
        [XmlElement(ElementName = "residentialStatusCode")]
        public string ResidentialStatusCode { get; set; }
        [XmlElement(ElementName = "residentialStatusValue")]
        public string ResidentialStatusValue { get; set; }
        [XmlElement(ElementName = "searchLegalActivityTypeVO")]
        public ActivityType ActivityType { get; set; }
        [XmlElement(ElementName = "identificationDocInfoVOS")]
        public IdentificationDocInfoVOS IdentificationDocInfo { get; set; }
    }
    [XmlRoot(ElementName = "searchLegalActivityTypeVO")]
    public class ActivityType
    {
        [XmlElement(ElementName = "id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [XmlElement(ElementName = "code")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [XmlElement(ElementName = "title")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }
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


    [XmlRoot(ElementName = "legalLatinInfoVO")]
    public class RealLatinInfo
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "passportNumber")]
        public string PassportNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "motherName")]
        public string MotherName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [XmlElement(ElementName = "grandFatherName")]
        public string GrandFatherName { get; set; }
    }

}