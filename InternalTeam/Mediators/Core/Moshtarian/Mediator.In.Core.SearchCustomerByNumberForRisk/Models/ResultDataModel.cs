using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchCustomerByNumberForRisk.Models
{
    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCityCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public string BirthCityName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerId { get; set; }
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
        public string BirthCountry { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCountryName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCertificateSerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ValidateCustomer { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LatinFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LatinLastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BirthCertificateIssueDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Nationality { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalityName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SeriNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IsSecondary { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string GeographicalAreaOfServiceProvisionValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string GeographicalAreaOfServiceProvisionCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<CustomerAddress> CustomerAddress { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CustomerJob CustomerJob { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string GrowthOrder { get; set; }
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
        public string CellPhoneNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MarriageDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DeathDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IsPolitical { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Shahab { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StockCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ContactNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NameDescPe { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterLocation { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string State { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterCountry { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterCountryIso { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UniversalId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CompanyActivity { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StockStatusValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CompanyType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterLocationCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisteredCapital { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterCountryName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public InstituteType InstituteType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ActivityLevelValue { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ActivityLevelFIU { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentExpirationDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentIssueDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocumentType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RegisterNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UpdateChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SearchLegalActivityType SearchLegalActivityType { get; set; }

        public static ResultData Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                BirthCityCode = responseModel.SearchCustomerVOs?.BirthCityCode,
                BirthCityName = responseModel.SearchCustomerVOs?.BirthCityName,
                BirthDate = responseModel.SearchCustomerVOs?.BirthDate,
                CustomerId = responseModel.SearchCustomerVOs?.CustomerId,
                DeathStatus = responseModel.SearchCustomerVOs?.DeathStatus,
                DegreeType = responseModel.SearchCustomerVOs?.DegreeType,
                FatherName = responseModel.SearchCustomerVOs?.FatherName,
                FirstName = responseModel.SearchCustomerVOs?.FirstName,
                GenderType = responseModel.SearchCustomerVOs?.GenderType,
                IdentificationNumber = responseModel.SearchCustomerVOs?.IdentificationNumber,
                LastName = responseModel.SearchCustomerVOs?.LastName,
                MarriageType = responseModel.SearchCustomerVOs?.MarriageType,
                NationalCode = responseModel.SearchCustomerVOs?.NationalCode,
                BirthCountry = responseModel.SearchCustomerVOs?.BirthCountry,
                BirthCountryName = responseModel.SearchCustomerVOs?.BirthCountryName,
                BirthCertificateSerialNumber = responseModel.SearchCustomerVOs?.BirthCertificateSerialNumber,
                ValidateCustomer = responseModel.SearchCustomerVOs?.ValidateCustomer,
                LatinFirstName = responseModel.SearchCustomerVOs?.LatinFirstName,
                LatinLastName = responseModel.SearchCustomerVOs?.LatinLastName,
                BirthCertificateIssueDate = responseModel.SearchCustomerVOs?.BirthCertificateIssueDate,
                Nationality = responseModel.SearchCustomerVOs?.Nationality,
                NationalityName = responseModel.SearchCustomerVOs?.NationalityName,
                SerialNumber = responseModel.SearchCustomerVOs?.SerialNumber,
                SeriNumber = responseModel.SearchCustomerVOs?.SeriNumber,
                IsSecondary = responseModel.SearchCustomerVOs?.IsSecondary,
                GeographicalAreaOfServiceProvisionValue = responseModel.SearchCustomerVOs?.GeographicalAreaOfServiceProvisionValue,
                GeographicalAreaOfServiceProvisionCode = responseModel.SearchCustomerVOs?.GeographicalAreaOfServiceProvisionCode,
                CustomerAddress = responseModel.SearchCustomerVOs?.AddressEsbVOList?.SearchCustomerAddressEsbVO != null ? responseModel.SearchCustomerVOs?.AddressEsbVOList?.SearchCustomerAddressEsbVO?.Select(item => new CustomerAddress
                {
                    Address = item.Address,
                    AddressType = item.AddressType,
                    CellphoneNo = item.CellphoneNo,
                    CityName = item.CityName,
                    Email = item.Email,
                    EparchyCode = item.EparchyCode,
                    PostCode = item.PostCode,
                    ProvinceCode = item.ProvinceCode,
                    CreateChannel = item.CreateChannel,
                    UpdateChannel = item.UpdateChannel
                }).ToList() :
                new List<CustomerAddress>(){ new CustomerAddress {
                    Address = responseModel.SearchCustomerVOs?.Address,
                    AddressType = responseModel.SearchCustomerVOs?.AddressType,
                    PostCode = responseModel.SearchCustomerVOs?.PostCode,
                    CellphoneNo = responseModel.SearchCustomerVOs?.CellphoneNo,
                    CityName = responseModel.SearchCustomerVOs?.CityName,
                    EparchyCode = responseModel.SearchCustomerVOs?.EparchyCode,
                    ProvinceCode = responseModel.SearchCustomerVOs?.ProvinceCode
                } }
                ,
                CustomerJob = responseModel.SearchCustomerVOs?.SearchCustomerJobVos?.SearchCustomerJobVo != null ? new CustomerJob
                {
                    Type = responseModel.SearchCustomerVOs?.SearchCustomerJobVos?.SearchCustomerJobVo?.Type,
                    Description = responseModel.SearchCustomerVOs?.SearchCustomerJobVos?.SearchCustomerJobVo?.Description,
                    TypeId = responseModel.SearchCustomerVOs?.SearchCustomerJobVos?.SearchCustomerJobVo?.TypeId,
                    JobTypeStatus = responseModel.SearchCustomerVOs?.SearchCustomerJobVos?.SearchCustomerJobVo?.JobTypeStatus
                } : null,
                GrowthOrder = responseModel.SearchCustomerVOs?.GrowthOrder,
                ApproveDate = responseModel.SearchCustomerVOs?.ApproveDate,
                ApproveType = responseModel.SearchCustomerVOs?.ApproveType,
                CreateBranchCode = responseModel.SearchCustomerVOs?.CreateBranchCode,
                CreateDate = responseModel.SearchCustomerVOs?.CreateDate,
                CreateTime = responseModel.SearchCustomerVOs?.CreateTime,
                CustomerType = responseModel.SearchCustomerVOs?.CustomerType,
                CellPhoneNumber = responseModel.SearchCustomerVOs?.CellphoneNumber,
                MarriageDate = responseModel.SearchCustomerVOs?.MarriageDate,
                DeathDate = responseModel.SearchCustomerVOs?.DeathDate,
                IsPolitical = responseModel.SearchCustomerVOs?.IsPolitical,
                Shahab = responseModel.SearchCustomerVOs?.Shahab,
                StockCode = responseModel.SearchCustomerVOs?.StockCode,
                ContactNumber = responseModel.SearchCustomerVOs?.ContactNumber,
                NameDescPe = responseModel.SearchCustomerVOs?.NameDescPe,
                RegisterLocation = responseModel.SearchCustomerVOs?.RegisterLocation,
                State = responseModel.SearchCustomerVOs?.State,
                RegisterCountry = responseModel.SearchCustomerVOs?.RegisterCountry,
                RegisterCountryIso = responseModel.SearchCustomerVOs?.RegisterCountryIso,
                UniversalId = responseModel.SearchCustomerVOs?.UniversalId,
                CompanyActivity = responseModel.SearchCustomerVOs?.CompanyActivity,
                StockStatusValue = responseModel.SearchCustomerVOs?.StockStatusValue,
                CompanyType = responseModel.SearchCustomerVOs?.CompanyType,
                RegisterLocationCode = responseModel.SearchCustomerVOs?.RegisterLocationCode,
                RegisteredCapital = responseModel.SearchCustomerVOs?.RegisteredCapital,
                RegisterCountryName = responseModel.SearchCustomerVOs?.RegisterCountryName,
                InstituteType = responseModel.SearchCustomerVOs?.InstituteTypeVO != null ?
                new InstituteType
                {
                    InstituteTypeId = responseModel.SearchCustomerVOs?.InstituteTypeVO?.InstituteTypeId,
                    InstituteTypeName = responseModel.SearchCustomerVOs?.InstituteTypeVO?.InstituteTypeName,
                } : null,
                ActivityLevelValue = responseModel.SearchCustomerVOs?.CustomerActivityVO?.ActivityLevelValue,
                ActivityLevelFIU = responseModel.SearchCustomerVOs?.CustomerActivityVO?.ActivityLevelFIU,
                IdentificationDocumentExpirationDate = responseModel.SearchCustomerVOs?.IdentificationDocumentExpirationDate,
                IdentificationDocumentIssueDate = responseModel.SearchCustomerVOs?.IdentificationDocumentIssueDate,
                IdentificationDocumentNumber = responseModel.SearchCustomerVOs?.IdentificationDocumentNumber,
                IdentificationDocumentType = responseModel.SearchCustomerVOs?.IdentificationDocumentType,
                RegisterDate = responseModel.SearchCustomerVOs?.RegisterDate,
                RegisterNumber = responseModel.SearchCustomerVOs?.RegisterNumber,
                NationalId = responseModel.SearchCustomerVOs?.NationalId,
                CreateChannel = responseModel.SearchCustomerVOs?.CreateChannel,
                UpdateChannel = responseModel.SearchCustomerVOs?.UpdateChannel,
                SearchLegalActivityType = responseModel.SearchCustomerVOs?.SearchLegalActivityTypeVO != null ?
                new SearchLegalActivityType
                {
                    Code = responseModel.SearchCustomerVOs?.SearchLegalActivityTypeVO?.Code,
                    Id = responseModel.SearchCustomerVOs?.SearchLegalActivityTypeVO?.Id,
                    Title = responseModel.SearchCustomerVOs?.SearchLegalActivityTypeVO?.Title,
                } : null,

            };
        }

    }

    public class CustomerAddress
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Address { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PostCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CellphoneNo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ProvinceCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EparchyCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CityName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AddressType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UpdateChannel { get; set; }

    }

    public class CustomerJob
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TypeId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string JobTypeStatus { get; set; }


    }
    public class InstituteType
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InstituteTypeId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InstituteTypeName { get; set; }

    }
    public class SearchLegalActivityType
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

    }

}
