using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryUnblockResult.Models
{
    public class InputRequest
    {
        public string DepositNumber { get; set; }

        public string AccountNumber { get; set; }

        public string LetterReceiptDate { get; set; }

        public string LetterTitle { get; set; }

        public string LetterContext { get; set; }

        public string LetterNumber { get; set; }

        public string LetterDate { get; set; }

        public string DeadlineDate { get; set; }

        public string LetterCause { get; set; }

        public string ContextImage { get; set; }

        public string SwiftCode { get; set; }

        public decimal CanceledBlockAmounts { get; set; }

        public bool Haspassword { get; set; }

        public string Password { get; set; }

        public Port UnblockPort { get; set; } = 0;

        public int? PersonType { get; set; }

        public int? Organization { get; set; }

        public string PersonCode { get; set; }

        public string BlockLetterNumber { get; set; }

        public string TransactionId { get; set; }

        public bool? IsReal { get; set; }
        public static InputRequest Create()
        {

            return new InputRequest
            {
                Organization = RandomGenerator.IntegerMaker.Get(),
                LetterNumber = RandomGenerator.StringMaker.Get(),
                AccountNumber = RandomGenerator.StringMaker.Get(),
                
                PersonType = RandomGenerator.IntegerMaker.Get(),
                PersonCode = RandomGenerator.StringMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                LetterReceiptDate = RandomGenerator.StringMaker.Get(),
                LetterTitle = RandomGenerator.StringMaker.Get(),
                LetterDate = RandomGenerator.StringMaker.Get(),
                DeadlineDate = RandomGenerator.StringMaker.Get(),
                LetterCause = RandomGenerator.StringMaker.Get(),
                SwiftCode = RandomGenerator.StringMaker.Get(),
                BlockLetterNumber = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.StringMaker.Get(),
                CanceledBlockAmounts = RandomGenerator.DecimalMaker.Get(),
                Haspassword = Faker.Boolean.Random(),
                UnblockPort = Port.Siagh,
                LetterContext = RandomGenerator.StringMaker.Get(),
                ContextImage = RandomGenerator.StringMaker.Get(),
                Password = RandomGenerator.StringMaker.Get(),
                IsReal = Faker.Boolean.Random(),
            };
        }
    }

public enum Port
{
    Pure = 0,

    Siagh = 1,

    Pod = 2,
}
}
//    public class EsbResulttt
//    {
//        public bool IsSuccess { get; set; }
//        public int RsCode { get; set; }
//        public string Message { get; set; }
//        public InputRequesttt ResultData { get; set; }
//    }
//    public class InputRequesttt
//    {
//        public string AccNum { get; set; }

//        public bool IsRial { get; set; }

//        public string Iban { get; set; }

//        public AccountType AccountType { get; set; }

//        public string CreateDate { get; set; }

//        public AccountStatus AccountStatus { get; set; }

//        public string LastChangeDate { get; set; }

//        public string ActualAmount { get; set; }

//        public string AvailableAmount { get; set; }

//        public string BesAmount { get; set; }

//        public string BedAmount { get; set; }

//        public string BlockAmount { get; set; }

//        public string BlockDate { get; set; }

//        public string StampCount { get; set; }

//        public string SignCount { get; set; }

//        public string SignDescription { get; set; }

//        public AccountOwnershipType AccountOwnershipType { get; set; }

//        public string CreateBranchCode { get; set; }

//        public CustomerList CustomerList { get; set; }

//        public AccountHaveSupportType AccountHaveSupportType { get; set; }

//        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }

//        public string TrusteeBranchCode { get; set; }

//        public string RsCode { get; set; }

//        public string TransactionCode { get; set; }

//        //public otherValues OtherValues { get; set; }

//        public string ErrorMessage { get; set; }

//        public string ResponseTimeMillis { get; set; }

//        public string RequestDateTime { get; set; }

//        public string ResponseDateTime { get; set; }

//        public CustomerPortionVOList CustomerPortionVOList { get; set; }
//    }
//    public class AccountStatus
//    {
//        public string Name { get; set; }
//        public string Description { get; set; }
//        public string Code { get; set; }
//    }
//    public class AccountOwnershipType
//    {
//        public string Name { get; set; }
//        public string Description { get; set; }
//        public string Code { get; set; }
//    }
//    public class CustomerList
//    {
//        public List<SearchEsbLegalCustomerVO> SearchEsbLegalCustomerVO { get; set; }

//        public List<SearchEsbRealCustomerVO> SearchEsbRealCustomerVO { get; set; }
//    }
//    public class AccountHaveSupportType
//    {
//        public string Name { get; set; }
//        public string Description { get; set; }
//        public string Code { get; set; }
//    }
//    public class AccountType
//    {
//        public string Description { get; set; }
//        public string Code { get; set; }
//    }
//    public class RightOfWithdrawalType
//    {
//        public string Name { get; set; }
//        public string Description { get; set; }
//        public string Code { get; set; }
//    }
//    public class Customer
//    {
//        public string Address { get; set; }

//        public string CustomerId { get; set; }

//        public string PostCode { get; set; }

//        public string ValidateCustomer { get; set; }

//        public string AddressType { get; set; }

//        public string ProvinceCode { get; set; }

//        public string CityName { get; set; }

//        public string EparchyCode { get; set; }

//        public string Cid { get; set; }

//        public string ApproveDate { get; set; }

//        public string ApproveType { get; set; }

//        public string CreateBranchCode { get; set; }

//        public string CreateDate { get; set; }

//        public string CreateTime { get; set; }

//        public string CustomerType { get; set; }

//        public string CellphoneNumber { get; set; }

//        public string CellphoneNo { get; set; }

//        public string Shahab { get; set; }

//        public string RsCode { get; set; }

//        public string TransactionCode { get; set; }

//        public string OtherValues { get; set; }

//        public string ErrorMessage { get; set; }

//        public string ResponseTimeMillis { get; set; }

//        public string RequestId { get; set; }

//        public string Email { get; set; }

//        public string State { get; set; }

//        public string UniversalId { get; set; }

//    }

//    public class SearchEsbLegalCustomerVO : Customer
//    {
//        public string NameDescPe { get; set; }

//        public string NationalId { get; set; }

//        public string RegisterDate { get; set; }

//        public string RegisterNumber { get; set; }

//        public string RegisterLocation { get; set; }

//        public string RegisterCountry { get; set; }

//        public string Name { get; set; }

//        public string CompanyType { get; set; }

//        public string CompanyActivity { get; set; }
//    }

//    public class SearchEsbRealCustomerVO : Customer
//    {
//        public string BirthCityCode { get; set; }

//        public string BirthCityName { get; set; }

//        public string BirthDate { get; set; }

//        public string DeathStatus { get; set; }

//        public string DegreeType { get; set; }

//        public string FatherName { get; set; }

//        public string FirstName { get; set; }

//        public string GenderType { get; set; }

//        public string LastName { get; set; }

//        public string MarriageType { get; set; }

//        public string NationalCode { get; set; }

//        public string BirthCertificateSerialNumber { get; set; }

//        public string SerialNumber { get; set; }

//        public string SeriNumber { get; set; }

//        public string IdentificationDocumentIssueDate { get; set; }

//        public string IdentificationDocumentExpirationDate { get; set; }

//        public string IdentificationDocumentNumber { get; set; }

//        public string IdentificationDocumentType { get; set; }

//        public string IdentificationNumber { get; set; }

//        public string BirthCountry { get; set; }

//        public string Nationality { get; set; }

//        public string LatinFirstName { get; set; }

//        public string LatinLastName { get; set; }
//    }

//    public class CustomerPortionVOList
//    {
//        public List<CustomerPortionVO> CustomerPortionVOs { get; set; }
//    }

//    public class CustomerPortionVO
//    {
//        public string CustomerNumber { get; set; }

//        public string Portion { get; set; }
//    }
//}

