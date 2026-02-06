using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Mediator.In.Core.GetCustomerAccountList.Helpers;
using System.Xml.Serialization;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetCustomerAccountList.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response?.CustomerAccountList?.AccountVO?.Select(x => new ResultData
                {
                    AccountNumber = x.AccNum,
                    AccountTitle = x.AccTitle,
                    Iban = x.Iban,
                    AccountType = new AccountTypeResultData
                    {
                        Description = x.AccountType?.Description,
                        Code = x.AccountType?.Code,
                        TreeRoot = x.AccountType?.TreeRoot,
                        Name = x.AccountType?.Name,
                    },
                    CreateDate = x.CreateDate,
                    AccountStatus = new AccountStatusResultData
                    {
                        Name = x.AccountStatus?.Name,
                        Description = x.AccountStatus?.Description,
                        Code = x?.AccountStatus?.Code,
                    },
                    LastChangeDate = x.LastChangeDate,
                    ActualAmount = x.ActualAmount,
                    AvailableAmount = x.AvailableAmount,
                    AvailableAmountForBlock = x.AvailableAmountForBlock,
                    BesAmount = x.BesAmount,
                    BedAmount = x.BedAmount,
                    BlockAmount = x.BlockAmount,
                    BlockDate = x.BlockDate,
                    StampCount = x.StampCount,
                    SignCount = x.SignCount,
                    SignDescription = x.SignDescription,
                    IsoCode = x.IsoCode,
                    AccountOwnershipType = x.AccountOwnershipType,
                    AccountCustomerType = new AccountCustomerTypeResultData
                    {
                        Name = x.AccountCustomerTypeVO?.Name,
                        Description = x.AccountCustomerTypeVO?.Description,
                        Code = x.AccountCustomerTypeVO?.Code,
                    },
                    CreateBranchCode = x.CreateBranchCode,
                    CustomerList = CommonHelpers.GenerateCustomerList(x.CustomerList),
                    AccountHaveSupportType = new AccountHaveSupportTypeResultData
                    {
                        Code = x.AccountHaveSupportType?.Code,
                        Description = x.AccountHaveSupportType?.Description,
                        Name = x.AccountHaveSupportType?.Name,
                    },
                    RightOfWithdrawalType = new RightOfWithdrawalTypeResultData
                    {
                        Code = x.RightOfWithdrawalType?.Code,
                        Description = x.RightOfWithdrawalType?.Description,
                        Name = x.RightOfWithdrawalType?.Name,
                    },
                    TrusteeBranchCode = x.TrusteeBranchCode,
                    CustomerPortionList = x.CustomerPortionVOList?.CustomerPortionVO?.Select(y => new CustomerPortionListResultData
                    {
                        CustomerNumber = y.CustomerNumber,
                        CustomerTitle = y.CustomerTitle,
                        Portion = y.Portion
                    }).ToList(),
                    IsRial = x.IsRial.ToSafeBool(),
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AccountNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AccountTitle { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Iban { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public AccountTypeResultData AccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public AccountStatusResultData AccountStatus { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LastChangeDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ActualAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AvailableAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AvailableAmountForBlock { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BesAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BedAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StampCount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SignCount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SignDescription { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IsoCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public AccountOwnershipType AccountOwnershipType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public AccountCustomerTypeResultData AccountCustomerType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateBranchCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<CustomerListResultData> CustomerList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public AccountHaveSupportTypeResultData AccountHaveSupportType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public RightOfWithdrawalTypeResultData RightOfWithdrawalType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TrusteeBranchCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<CustomerPortionListResultData> CustomerPortionList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool IsRial { get; set; }
    }

    public class RightOfWithdrawalTypeResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
    }

    public class AccountHaveSupportTypeResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
    }

    public class AccountStatusResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
    }

    public class AccountTypeResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TreeRoot { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
    }

    public class CustomerListResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ShahabServiceStatusValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool IsPolitical { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ContactNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalityName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterCountryName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterCountryIso { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InvalidActivityReason { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerSegmentCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerSegmentValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerActivityTypeCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerZoneActivityValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerZoneActivityCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StockStatusValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterLocationCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Assets { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EconomicalSectionName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EconomicalSectionCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EconomicalCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LegalOwnerShipCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LegalOwnerShipValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FoundationNames { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ActivityStatusCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ActivityStatusName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerActivityTypeValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public LegalLatinInfoVO LegalLatinInfo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ShahabServiceStatusCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCityCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCityName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DeathStatus { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DegreeType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FatherName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string GenderType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MarriageType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCertificateSerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ValidateCustomer { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Nationality { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SeriNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool IsSecondary { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<AddressEsbListResultData> AddressList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Cid { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ApproveDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ApproveType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateBranchCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateTime { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CellphoneNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Shahab { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool IsVerifiedCellPhoneNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MarriageDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCountry { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCountryName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UniversalId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentExpirationDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentIssueDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DeathDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCertificateIssueDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerGroup { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OldAccountTypeNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NameDescPe { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterLocation { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string State { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CompanyActivity { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CompanyType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public AddressEsbListResultData AddressEsbList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCountryCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SerialTypeCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SerialTypeValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool LiveStatus { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<JobInfo> JobInfo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public RealLatinInfo RealLatinInfo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<IdentificationDocInfoVO> IdentificationDocInfo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LatinFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LatinLastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterCountry { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ResidentialStatusCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ResidentialStatusValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ActivityType ActivityType { get; set; }
    }

    public class AddressEsbListResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Address { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PostCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CellphoneNo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AddressType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ProvinceCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CityName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EparchyCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UpdateChannel { get; set; }
    }

    public class AccountCustomerTypeResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
    }

    public class CustomerPortionListResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerTitle { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Portion { get; set; }
    }
}
