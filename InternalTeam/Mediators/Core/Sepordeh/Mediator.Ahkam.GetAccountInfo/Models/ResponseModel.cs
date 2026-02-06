using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.Ahkam.GetAccountInfo.Models
{
    [XmlRoot(ElementName = "accountType")]
    public class AccountTypeVOs
    {
        [XmlElement(ElementName = "treeRoot")]
        public string TreeRoot { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountStatus")]
    public class AccountStatusVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountOwnershipType")]
    public class AccountOwnershipTypeVO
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
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
    public class SearchEsbRealCustomerVO : CustomerVO
    {
        [XmlElement(ElementName = "birthCityCode")]
        public string BirthCityCode { get; set; }

        [XmlElement(ElementName = "birthCityName")]
        public string BirthCityName { get; set; }

        [XmlElement(ElementName = "birthDate")]
        public string BirthDate { get; set; }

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

        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }

        [XmlElement(ElementName = "marriageType")]
        public string MarriageType { get; set; }

        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "isSecondary")]
        public string IsSecondary { get; set; }

        [XmlElement(ElementName = "birthCertificateSerialNumber")]
        public string BirthCertificateSerialNumber { get; set; }

        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }

        [XmlElement(ElementName = "seriNumber")]
        public string SeriNumber { get; set; }

        [XmlElement(ElementName = "identificationDocumentIssueDate")]
        public string IdentificationDocumentIssueDate { get; set; }

        [XmlElement(ElementName = "identificationDocumentExpirationDate")]
        public string IdentificationDocumentExpirationDate { get; set; }

        [XmlElement(ElementName = "identificationDocumentNumber")]
        public string IdentificationDocumentNumber { get; set; }

        [XmlElement(ElementName = "identificationDocumentType")]
        public string IdentificationDocumentType { get; set; }

        [XmlElement(ElementName = "identificationNumber")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "birthCountry")]
        public string BirthCountry { get; set; }

        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }

        [XmlElement(ElementName = "latinFirstName")]
        public string LatinFirstName { get; set; }

        [XmlElement(ElementName = "latinLastName")]
        public string LatinLastName { get; set; }
    }
    [XmlRoot(ElementName = "customerList")]
    public class CustomerList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO")]
        public List<SearchEsbLegalCustomerVO> SearchEsbLegalCustomerVO { get; set; }

        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
        public List<SearchEsbRealCustomerVO> SearchEsbRealCustomerVO { get; set; }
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
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
    public class CustomerPortionVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }
    }
    [XmlRoot(ElementName = "customerPortionVOList")]
    public class CustomerPortionVOList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
        public List<CustomerPortionVO> CustomerPortionVOs { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "accNum")]
        public string AccNum { get; set; }

        [XmlElement(ElementName = "isRial")]
        public bool IsRial { get; set; }

        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }

        [XmlElement(ElementName = "accountType")]
        public AccountTypeVOs AccountType { get; set; }

        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }

        [XmlElement(ElementName = "accountStatus")]
        public AccountStatusVO AccountStatus { get; set; }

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

        [XmlElement(ElementName = "accountOwnershipType")]
        public AccountOwnershipTypeVO AccountOwnershipType { get; set; }

        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }

        [XmlElement(ElementName = "customerList")]
        public CustomerList CustomerList { get; set; }

        [XmlElement(ElementName = "AccountHaveSupportType")]
        public AccountHaveSupportType AccountHaveSupportType { get; set; }

        [XmlElement(ElementName = "customerPortionVOList")]
        public CustomerPortionVOList CustomerPortionVOList { get; set; }

        [XmlElement(ElementName = "accountCustomerTypeVO")]
        public AccountCustomerTypeVO AccountCustomerTypeVO { get; set; }

        [XmlElement(ElementName = "RightOfWithdrawalType")]
        public RightOfWithdrawalTypeVO RightOfWithdrawalType { get; set; }

        [XmlElement(ElementName = "trusteeBranchCode")]
        public string TrusteeBranchCode { get; set; }
        [XmlElement(ElementName = "followCode")]
        public string FollowCode { get; set; }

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

        [XmlElement(ElementName = "accTitle")]
        public string AccTitle { get; set; }

    }
    public class CustomerVO
    {
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }

        [XmlElement(ElementName = "customerId")]
        public string CustomerId { get; set; }

        [XmlElement(ElementName = "postCode")]
        public string PostCode { get; set; }

        [XmlElement(ElementName = "validateCustomer")]
        public string ValidateCustomer { get; set; }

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

        [XmlElement(ElementName = "cellphoneNo")]
        public string CellphoneNo { get; set; }

        [XmlElement(ElementName = "shahab")]
        public string Shahab { get; set; }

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

        [XmlElement(ElementName = "email")]
        public string Email { get; set; }

        [XmlElement(ElementName = "state")]
        public string State { get; set; }

        [XmlElement(ElementName = "universalId")]
        public string UniversalId { get; set; }

    }
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO")]
    public class SearchEsbLegalCustomerVO : CustomerVO
    {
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

        [XmlElement(ElementName = "registerCountry")]
        public string RegisterCountry { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "companyType")]
        public string CompanyType { get; set; }

        [XmlElement(ElementName = "companyActivity")]
        public string CompanyActivity { get; set; }
    }
    [XmlRoot(ElementName = "RightOfWithdrawalType")]
    public class RightOfWithdrawalTypeVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public partial class otherValues
    {
        public string GetValue(string name)
        {
            return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                : "";
        }
        private otherValuesEntry[] entryField;
        /// <remarks/>
        [XmlElement("entry")]
        public otherValuesEntry[] entry
        {
            get
            {
                return entryField;
            }
            set
            {
                entryField = value;
            }
        }
    }
    /// <remarks/>
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class otherValuesEntry
    {
        private string[] stringField;
        private object nullField;

        /// <remarks/>
        [XmlElement("string")]
        public string[] @string
        {
            get
            {
                return stringField;
            }
            set
            {
                stringField = value;
            }
        }
        /// <remarks/>
        public object @null
        {
            get
            {
                return nullField;
            }
            set
            {
                nullField = value;
            }
        }
    }
}