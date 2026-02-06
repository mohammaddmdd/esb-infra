using Newtonsoft.Json;
using System.Collections.Generic;
using Newtonsoft.Json.Converters;


namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryUnblockResult.Models
{
    public class EsbResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public string AccountNum { get; set; }
        public string Iban { get; set; }
        public string CreateDate { get; set; }
        public string LastChangeDate { get; set; }
        public decimal? BesAmount { get; set; }
        public decimal? BedAmount { get; set; }
        public decimal? BlockAmount { get; set; }
        public string BlockDate { get; set; }
        public string StampCount { get; set; }
        public string SignCount { get; set; }
        public string SignDescription { get; set; }
        public string CreateBranchCode { get; set; }
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }
        public decimal? ActualAmount { get; set; }
        public decimal? AvailableAmount { get; set; }
        public string TrusteeBranchCode { get; set; }
        public AccountType AccountType { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public AccountOwnershipType AccountOwnershipType { get; set; }
        public List<Customer> CustomerList { get; set; }
        public List<CustomerPortion> CustomerPortions { get; set; }
    }

    public enum CustomerType
    {
        RealCustomer,
        LegalCustomer,
        ForeignRealCustomer,
        ForeignLegalCustomer
    }

    public class RightOfWithdrawalType
    {
        public int? Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class Customer
    {
        //[JsonConverter(typeof(StringEnumConverter))]
        public CustomerType CustomerType { get; set; }
        public string Address { get; set; }
        public string CustomerId { get; set; }
        public string PostCode { get; set; }
        public string State { get; set; }
        public string ValidateCustomer { get; set; }
        public string CellphoneNo { get; set; }
        public string Email { get; set; }
        public string AddressType { get; set; }
        public string ProvinceCode { get; set; }
        public string CityName { get; set; }
        public string EparchyCode { get; set; }
        public string Cid { get; set; }
        public string ApproveDate { get; set; }
        public string ApproveType { get; set; }
        public string CreateBranchCode { get; set; }
        public string CreateDate { get; set; }
        public string CreateTime { get; set; }
        public string CellphoneNumber { get; set; }
        public string Shahab { get; set; }

        //legal customer specific properties
        public string NameDescPe { get; set; }
        public string CompanyActivity { get; set; }
        public string CompanyType { get; set; }
        public string NationalId { get; set; }
        public string RegisterDate { get; set; }
        public string RegisterNumber { get; set; }
        public string RegisterLocation { get; set; }
        public string RegisterCountry { get; set; }
        public string UniversalId { get; set; }
        public string Name { get; set; }


        //real customer specific properties
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BirthDate { get; set; }
        public string DeathStatus { get; set; }
        public string DegreeType { get; set; }
        public string FatherName { get; set; }
        public string GenderType { get; set; }
        public string IdentificationNumber { get; set; }
        public string MarriageType { get; set; }
        public string BirthCityCode { get; set; }
        public string BirthCityName { get; set; }
        public string BirthCertificateSerialNumber { get; set; }
        public string SerialNumber { get; set; }
        public string SeriNumber { get; set; }
        public string IdentificationDocumentIssueDate { get; set; }
        public string IdentificationDocumentExpirationDate { get; set; }
        public string IdentificationDocumentNumber { get; set; }
        public string IdentificationDocumentType { get; set; }
        public string BirthCountry { get; set; }
        public string Nationality { get; set; }
        public string LatinFirstName { get; set; }
        public string LatinLastName { get; set; }
    }

    public class AccountType
    {
        public int? Code { get; set; }
        public string Description { get; set; }
    }

    public class AccountStatus
    {
        public int? Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class AccountOwnershipType
    {
        public int? Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class CustomerPortion
    {
        public string CustomerNumber { get; set; }
        public int Portion { get; set; }
    }

}