using Newtonsoft.Json;
using System.Collections.Generic;
using Newtonsoft.Json.Converters;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using System;
using ServiceBus.ApiGateway.Core.Business.CoreModels;

namespace Mediator.Ahkam.GetAccountInfo.Models
{

    public class ResultDataModel
    {
        public string AccountNum { get; set; }
        public string AccountTitle { get; set; }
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
        public string FollowCode { get; set; }
        public AccountType AccountType { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public AccountOwnershipType AccountOwnershipType { get; set; }
        public List<Customer> CustomerList { get; set; }
        public List<CustomerPortion> CustomerPortions { get; set; }
        public AccountTypeVO AccountCustomerType { get; set; }
        public AccountTypeVO AccountHaveSupportType { get; set; }
        public static ResultDataModel Create(ResponseModel responseModel)
        {
            return new ResultDataModel
            {
                AccountNum = responseModel.AccNum,
                AccountTitle = responseModel.AccTitle,
                Iban = responseModel.Iban,
                CreateDate = responseModel.CreateDate,
                LastChangeDate = responseModel.LastChangeDate,
                BlockDate = responseModel.BlockDate,
                StampCount = responseModel.StampCount,
                SignCount = responseModel.SignCount,
                TrusteeBranchCode = responseModel.TrusteeBranchCode,
                FollowCode = responseModel.FollowCode,
                CreateBranchCode = responseModel.CreateBranchCode,
                SignDescription = responseModel.SignDescription,
                BesAmount = ExtractValueAsDecimal(responseModel.BesAmount),
                BedAmount = ExtractValueAsDecimal(responseModel.BedAmount),
                BlockAmount = ExtractValueAsDecimal(responseModel.BlockAmount),
                AvailableAmount = ExtractValueAsDecimal(responseModel.AvailableAmount),
                ActualAmount = ExtractValueAsDecimal(responseModel.ActualAmount),
                AccountOwnershipType = new Models.AccountOwnershipType()
                {
                    Code = ExtractValueAsInt(responseModel.AccountOwnershipType?.Code),
                    Name = responseModel.AccountOwnershipType?.Name,
                    Description = responseModel.AccountOwnershipType?.Description
                },
                AccountStatus = new Models.AccountStatus
                {
                    Code = ExtractValueAsInt(responseModel.AccountStatus?.Code),
                    Name = responseModel.AccountStatus?.Name,
                    Description = responseModel.AccountStatus?.Description
                },
                AccountType = new Models.AccountType
                {
                    Code = ExtractValueAsInt(responseModel.AccountType?.Code),
                    Description = responseModel.AccountType?.Description,
                    TreeRoot = responseModel.AccountType?.TreeRoot
                },
                RightOfWithdrawalType = new Models.RightOfWithdrawalType
                {
                    Code = ExtractValueAsInt(responseModel.RightOfWithdrawalType?.Code),
                    Name = responseModel.RightOfWithdrawalType?.Name,
                    Description = responseModel.RightOfWithdrawalType?.Description
                },
                CustomerList = GetCustomers(responseModel?.CustomerList),
                CustomerPortions = GetCustomerPortions(responseModel?.CustomerPortionVOList),
                AccountCustomerType = new Models.AccountTypeVO
                {
                    Code = responseModel.AccountCustomerTypeVO?.Code,
                    Name = responseModel.AccountCustomerTypeVO?.Name,
                    Description = responseModel.AccountCustomerTypeVO?.Description
                },
                AccountHaveSupportType = new Models.AccountTypeVO
                {
                    Code = responseModel.AccountHaveSupportType?.Code,
                    Name = responseModel.AccountHaveSupportType?.Name,
                    Description = responseModel.AccountHaveSupportType?.Description
                }
            };
        }

        private static List<CustomerPortion> GetCustomerPortions(CustomerPortionVOList customerPortionVOList)
        {

            return customerPortionVOList?.CustomerPortionVOs?.Select(x => new CustomerPortion
            {
                CustomerNumber = x.CustomerNumber,
                Portion = x.Portion.ToSafeInt()
            }).ToList();
        }

        private static List<Customer> GetCustomers(CustomerList customerList)
        {
            var customers = new List<Customer>();

            if (customerList != null && (bool)customerList?.SearchEsbLegalCustomerVO.Any())
                customerList?.SearchEsbLegalCustomerVO.ForEach(item => customers.Add(GetCustomer(item)));

            if (customerList != null && (bool)customerList?.SearchEsbRealCustomerVO.Any())
                customerList?.SearchEsbRealCustomerVO.ForEach(item => customers.Add(GetCustomer(item)));
            return customers;
        }

        public static Customer GetCustomer(CustomerVO customer)
        {
            var responseCustomer = new Customer
            {
                RequestId = customer.RequestId,
                Email = customer.Email,
                Address = customer.Address,
                CustomerId = customer.CustomerId,
                PostCode = customer.PostCode,
                ValidateCustomer = customer.ValidateCustomer,
                CellphoneNo = customer.CellphoneNo,
                AddressType = customer.AddressType,
                ProvinceCode = customer.ProvinceCode,
                CityName = customer.CityName,
                EparchyCode = customer.EparchyCode,
                Cid = customer.Cid,
                ApproveDate = customer.ApproveDate,
                ApproveType = customer.ApproveType,
                CreateBranchCode = customer.CreateBranchCode,
                CreateDate = customer.CreateDate,
                CreateTime = customer.CreateTime,
                CellphoneNumber = customer.CellphoneNumber,
                Shahab = customer.Shahab,
                UniversalId = customer.UniversalId
            };

            if (customer is SearchEsbLegalCustomerVO legalCustomer)
            {
                responseCustomer.CustomerType = ExtractCustomerType(legalCustomer);
                responseCustomer.NationalId = ExtractNationalId(legalCustomer);
                responseCustomer.NameDescPe = string.IsNullOrEmpty(legalCustomer.NameDescPe) ? legalCustomer.Name : legalCustomer.NameDescPe;
                responseCustomer.CompanyActivity = legalCustomer.CompanyActivity;
                responseCustomer.CompanyType = legalCustomer.CompanyType;
                responseCustomer.RegisterDate = legalCustomer.RegisterDate;
                responseCustomer.RegisterNumber = legalCustomer.RegisterNumber;
                responseCustomer.RegisterLocation = legalCustomer.RegisterLocation;
                responseCustomer.RegisterCountry = legalCustomer.RegisterCountry;
                responseCustomer.State = string.IsNullOrEmpty(legalCustomer.State) ? "فعال" : legalCustomer.State;

            }
            else if (customer is SearchEsbRealCustomerVO realCustomer)
            {
                responseCustomer.CustomerType = ExtractCustomerType(realCustomer);
                responseCustomer.NationalCode = ExtractNationalCode(realCustomer);
                responseCustomer.FirstName = realCustomer.FirstName;
                responseCustomer.LastName = realCustomer.LastName;
                responseCustomer.FatherName = realCustomer.FatherName;
                responseCustomer.BirthDate = realCustomer.BirthDate;
                responseCustomer.DeathStatus = realCustomer.DeathStatus;
                responseCustomer.DegreeType = realCustomer.DegreeType;
                responseCustomer.GenderType = realCustomer.GenderType;
                responseCustomer.IdentificationNumber = realCustomer.IdentificationNumber;
                responseCustomer.MarriageType = realCustomer.MarriageType;
                responseCustomer.IsSecondary = realCustomer.IsSecondary;
                responseCustomer.BirthCityCode = realCustomer.BirthCityCode;
                responseCustomer.BirthCityName = realCustomer.BirthCityName;
                responseCustomer.BirthCertificateSerialNumber = realCustomer.BirthCertificateSerialNumber;
                responseCustomer.SerialNumber = realCustomer.SerialNumber;
                responseCustomer.SeriNumber = realCustomer.SeriNumber;
                responseCustomer.IdentificationDocumentIssueDate = realCustomer.IdentificationDocumentIssueDate;
                responseCustomer.IdentificationDocumentExpirationDate = realCustomer.IdentificationDocumentExpirationDate;
                responseCustomer.IdentificationDocumentNumber = realCustomer.IdentificationDocumentNumber;
                responseCustomer.IdentificationDocumentType = realCustomer.IdentificationDocumentType;
                responseCustomer.BirthCountry = realCustomer.BirthCountry;
                responseCustomer.Nationality = realCustomer.Nationality;
                responseCustomer.LatinFirstName = realCustomer.LatinFirstName;
                responseCustomer.LatinLastName = realCustomer.LatinLastName;
                responseCustomer.State = realCustomer.State;
            }

            return responseCustomer;
        }

        private static string ExtractNationalId(SearchEsbLegalCustomerVO legalCustomer)
        {
            if (string.IsNullOrEmpty(legalCustomer.CustomerType))
                return string.IsNullOrWhiteSpace(legalCustomer.UniversalId) ? legalCustomer.NationalId : legalCustomer.UniversalId;

            if (legalCustomer.CustomerType == "LegalCustomer") return legalCustomer.NationalId;

            if (legalCustomer.CustomerType == "ForeignLegalCustomer")
                return string.IsNullOrWhiteSpace(legalCustomer.UniversalId) ? legalCustomer.NationalId : legalCustomer.UniversalId;

            throw new NotSupportedException(legalCustomer.CustomerType);//todo: ask
        }
        private static string ExtractNationalCode(SearchEsbRealCustomerVO realCustomer)
        {

            if (string.IsNullOrEmpty(realCustomer.CustomerType))
                return string.IsNullOrWhiteSpace(realCustomer.UniversalId) ? realCustomer.NationalCode : realCustomer.UniversalId;

            if (realCustomer.CustomerType == "RealCustomer") return realCustomer.NationalCode;

            if (realCustomer.CustomerType == "ForeignRealCustomer")
                return string.IsNullOrWhiteSpace(realCustomer.UniversalId) ? realCustomer.NationalCode : realCustomer.UniversalId;

            throw new NotSupportedException(realCustomer.CustomerType);//todo: ask
        }

        private static CustomerType ExtractCustomerType(SearchEsbRealCustomerVO realCustomer)
        {
            if (string.IsNullOrEmpty(realCustomer.CustomerType))
                return CustomerType.RealCustomer;

            if (realCustomer.CustomerType == "RealCustomer") return CustomerType.RealCustomer;

            if (realCustomer.CustomerType == "ForeignRealCustomer") return CustomerType.ForeignRealCustomer;

            throw new NotSupportedException(realCustomer.CustomerType);//todo: ask
        }

        private static CustomerType ExtractCustomerType(SearchEsbLegalCustomerVO legalCustomer)
        {
            if (string.IsNullOrEmpty(legalCustomer.CustomerType))
                return CustomerType.LegalCustomer;

            if (legalCustomer.CustomerType == "LegalCustomer")
                return CustomerType.LegalCustomer;

            if (legalCustomer.CustomerType == "ForeignLegalCustomer")
                return CustomerType.ForeignLegalCustomer;

            throw new NotSupportedException(legalCustomer.CustomerType);//todo: ask
        }

        public static decimal? ExtractValueAsDecimal(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : (decimal?)value.ToSafeDecimal();
        }
        private static int? ExtractValueAsInt(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : (int?)value.ToSafeInt();
        }
    }
    public class AccountTypeVO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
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
        [JsonConverter(typeof(StringEnumConverter))]
        public CustomerType CustomerType { get; set; }
        public string Address { get; set; }
        public string CustomerId { get; set; }
        public string PostCode { get; set; }
        public string State { get; set; }
        public string ValidateCustomer { get; set; }
        public string CellphoneNo { get; set; }
        public string Email { get; set; }
        public string RequestId { get; set; }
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
        public string IsSecondary { get; set; }
        public string BirthCityCode { get; set; }
        public string BirthCityName { get; set; }
        public string BirthCertificateSerialNumber { get; set; }
        public string SerialNumber { get; set; }
        public string SeriNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentIssueDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentExpirationDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCountry { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Nationality { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LatinFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LatinLastName { get; set; }
    }

    public class AccountType
    {
        public int? Code { get; set; }
        public string Description { get; set; }
        public string TreeRoot { get; set; }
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