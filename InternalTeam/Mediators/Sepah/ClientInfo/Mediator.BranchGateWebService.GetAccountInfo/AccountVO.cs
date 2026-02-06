using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.BranchGateWebService.GetAccountInfo
{
    [XmlRoot(ElementName = "accountType")]
    public class AccountType
    {
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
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
        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }
        [XmlElement(ElementName = "seriNumber")]
        public string SeriNumber { get; set; }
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
        [XmlElement(ElementName = "birthCountry")]
        public string BirthCountry { get; set; }
        [XmlElement(ElementName = "nationality")]
        public string Nationality { get; set; }
        [XmlElement(ElementName = "identificationDocumentExpirationDate")]
        public string IdentificationDocumentExpirationDate { get; set; }
        [XmlElement(ElementName = "identificationDocumentNumber")]
        public string IdentificationDocumentNumber { get; set; }
        [XmlElement(ElementName = "identificationDocumentType")]
        public string IdentificationDocumentType { get; set; }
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

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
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
        [System.Xml.Serialization.XmlElementAttribute("entry")]
        public otherValuesEntry[] entry
        {
            get
            {
                return this.entryField;
            }
            set
            {
                this.entryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class otherValuesEntry
    {

        private string[] stringField;

        private object nullField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("string")]
        public string[] @string
        {
            get
            {
                return this.stringField;
            }
            set
            {
                this.stringField = value;
            }
        }

        /// <remarks/>
        public object @null
        {
            get
            {
                return this.nullField;
            }
            set
            {
                this.nullField = value;
            }
        }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountVO")]
    public class AccountVO
    {
        [XmlElement(ElementName = "accNum")]
        public string AccNum { get; set; }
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
        public AccountOwnershipType AccountOwnershipType { get; set; }
        [XmlElement(ElementName = "accountCustomerTypeVO")]
        public AccountCustomerTypeVO AccountCustomerTypeVO { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "AccountHaveSupportType")]
        public AccountHaveSupportType AccountHaveSupportType { get; set; }
        [XmlElement(ElementName = "RightOfWithdrawalType")]
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }
        [XmlElement(ElementName = "trusteeBranchCode")]
        public string TrusteeBranchCode { get; set; }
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
    public class AccountCustomerTypeVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }
}


