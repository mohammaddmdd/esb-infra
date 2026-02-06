using Mediator.In.Core.GetCustomerAccountList.Models;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mediator.In.Core.GetCustomerAccountList.Helpers
{
    public class CommonHelpers
    {
        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem>
                {
                    new ErrorItem {Code = 3064, ParamName = "CustomerNumber"},
                    new ErrorItem {Code = 3064, ParamName = "NationalCode"},
                });
            }
        }

        public static List<CustomerListResultData> GenerateCustomerList(CustomerList customerList)
        {
            if (customerList == null)
                return null;

            var customerListResultData = new List<CustomerListResultData>();
            customerListResultData.AddRange(customerList.SearchEsbRealCustomerVO?.Select(x => new CustomerListResultData
            {
                ShahabServiceStatusCode = x.ShahabServiceStatusCode,
                ShahabServiceStatusValue = x.ShahabServiceStatusValue,
                ContactNumber = x.ContactNumber,
                NationalityName = x.NationalityName,
                RegisterCountryName = x.RegisterCountryName,
                RegisterCountryIso = x.RegisterCountryIso,
                BirthCountryCode = x.BirthCountryCode,
                SerialTypeCode = x.SerialTypeCode,
                SerialTypeValue = x.SerialTypeValue,
                RegisterValue = x.RegisterValue,
                RegisterCode = x.RegisterCode,
                LiveStatus = x.LiveStatus.ToSafeBool(),
                CustomerSegmentCode = x.CustomerSegmentCode,
                CustomerSegmentValue = x.CustomerSegmentValue,
                CustomerActivityTypeCode = x.CustomerActivityTypeCode,
                CustomerZoneActivityValue = x.CustomerZoneActivityValue,
                CustomerZoneActivityCode = x.CustomerZoneActivityCode,
                CustomerActivityTypeValue = x.CustomerActivityTypeValue,
                JobInfo = x.JobInfo?.JobInfoList,
                RealLatinInfo = new RealLatinInfo
                {
                    FatherName = x.RealLatinInfo?.FatherName,
                    FirstName = x.RealLatinInfo?.FirstName,
                    Address = x.RealLatinInfo?.Address,
                    LastName = x.RealLatinInfo?.LastName,
                    PassportNumber = x.RealLatinInfo?.PassportNumber,
                    MotherName = x.RealLatinInfo?.MotherName,
                    GrandFatherName = x.RealLatinInfo?.GrandFatherName,
                },
                IsPolitical = x.IsPolitical.ToSafeBool(),
                LatinFirstName = x.LatinFirstName,
                LatinLastName = x.LatinLastName,
                BirthCityCode = x.BirthCityCode,
                BirthCityName = x.BirthCityName,
                BirthDate = x.BirthDate,
                CustomerNumber = x.CustomerId,
                DeathStatus = x.DeathStatus,
                DegreeType = x.DegreeType,
                FatherName = x.FatherName,
                FirstName = x.FirstName,
                LastName = x.LastName,
                GenderType = x.GenderType,
                IdentificationNumber = x.IdentificationNumber,
                MarriageType = x.MarriageType,
                NationalCode = x.NationalCode,
                BirthCertificateSerialNumber = x.BirthCertificateSerialNumber,
                ValidateCustomer = x.ValidateCustomer,
                Nationality = x.Nationality,
                SerialNumber = x.SerialNumber,
                SeriNumber = x.SeriNumber,
                IsSecondary = x.IsSecondary.ToSafeBool(),
                AddressList = (x.AddressEsbVOList != null && x.AddressEsbVOList.SearchCustomerAddressEsbVO.Any()) ?
                    x.AddressEsbVOList?.SearchCustomerAddressEsbVO?.Select(y => new AddressEsbListResultData
                    {
                        Address = y.Address,
                        PostCode = y.PostCode,
                        CellphoneNo = y.CellphoneNo,
                        AddressType = y.AddressType,
                        ProvinceCode = y.ProvinceCode,
                        CityName = y.CityName,
                        EparchyCode = y.EparchyCode,
                        Email = y.Email,
                        CreateChannel = y.CreateChannel,
                        UpdateChannel = y.UpdateChannel
                    })?.ToList() : null,
                Cid = x.Cid,
                ApproveDate = x.ApproveDate,
                ApproveType = x.ApproveType,
                CreateBranchCode = x.CreateBranchCode,
                CreateDate = x.CreateDate,
                CreateTime = x.CreateTime,
                CustomerType = x.CustomerType,
                CellphoneNumber = x.CellphoneNumber,
                Shahab = x.Shahab,
                IsVerifiedCellPhoneNumber = x.IsVerifiedCellPhoneNumber.ToSafeBool(),
                MarriageDate = x.MarriageDate,
                BirthCountry = x.BirthCountry,
                BirthCountryName = x.BirthCountryName,
                UniversalId = x.UniversalId,
                IdentificationDocumentExpirationDate = x.IdentificationDocumentExpirationDate,
                IdentificationDocumentIssueDate = x.IdentificationDocumentIssueDate,
                IdentificationDocumentNumber = x.IdentificationDocumentNumber,
                IdentificationDocumentType = x.IdentificationDocumentType,
                DeathDate = x.DeathDate,
                BirthCertificateIssueDate = x.BirthCertificateIssueDate,
                CustomerGroup = x.CustomerGroup,
                OldAccountTypeNumber = x.OtherValues?.GetValue("oldAccountTypeNumber"),
                ResidentialStatusValue = x.ResidentialStatusValue,
                ResidentialStatusCode = x.ResidentialStatusCode,
                IdentificationDocInfo = (x.IdentificationDocInfo != null && x.IdentificationDocInfo.IdentificationDocInfoVO.Any()) ?
                x.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new IdentificationDocInfoVO
                {
                    IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                    IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                    IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                    IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                }).ToList() : null,
            }).ToList());
            customerListResultData.AddRange(customerList.SearchEsbLegalCustomerVO?.Select(x => new CustomerListResultData
            {
                ShahabServiceStatusCode = x.ShahabServiceStatusCode,
                ShahabServiceStatusValue = x.ShahabServiceStatusValue,
                IsPolitical = x.IsPolitical.ToSafeBool(),
                ContactNumber = x.ContactNumber,
                NationalityName = x.NationalityName,
                RegisterCountryName = x.RegisterCountryName,
                RegisterCountryIso = x.RegisterCountryIso,
                InvalidActivityReason = x.InvalidActivityReason,
                NationalId = x.NationalId,
                CustomerSegmentCode = x.CustomerSegmentCode,
                CustomerSegmentValue = x.CustomerSegmentValue,
                CustomerActivityTypeCode = x.CustomerActivityTypeCode,
                CustomerZoneActivityValue = x.CustomerZoneActivityValue,
                CustomerZoneActivityCode = x.CustomerZoneActivityCode,
                StockStatusValue = x.StockStatusValue,
                RegisterLocationCode = x.RegisterLocationCode,
                Assets = x.Assets,
                EconomicalSectionName = x.EconomicalSectionName,
                EconomicalSectionCode = x.EconomicalSectionCode,
                EconomicalCode = x.EconomicalCode,
                LegalOwnerShipCode = x.LegalOwnerShipCode,
                LegalOwnerShipValue = x.LegalOwnerShipValue,
                FoundationNames = x.FoundationNames,
                ActivityStatusCode = x.ActivityStatusCode,
                ActivityStatusName = x.ActivityStatusName,
                CustomerActivityTypeValue = x.CustomerActivityTypeValue,
                IdentificationDocInfo = (x.IdentificationDocInfo != null && x.IdentificationDocInfo.IdentificationDocInfoVO.Any()) ?
                x.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new IdentificationDocInfoVO
                {
                    IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                    IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                    IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                    IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                }).ToList() : null,
                RegisterCountry = x.RegisterCountry,
                ResidentialStatusValue = x.ResidentialStatusValue,
                ResidentialStatusCode = x.ResidentialStatusCode,
                ActivityType = x.ActivityType,
                CustomerNumber = x.CustomerId,
                NameDescPe = x.NameDescPe,
                NationalCode = x.NationalId,
                RegisterDate = x.RegisterDate,
                RegisterNumber = x.RegisterNumber,
                RegisterLocation = x.RegisterLocation,
                State = x.State,
                ValidateCustomer = x.ValidateCustomer,
                Nationality = x.Nationality,
                CompanyActivity = x.CompanyActivity,
                CompanyType = x.CompanyType,
                AddressList = (x.AddressEsbVOList != null && x.AddressEsbVOList.SearchCustomerAddressEsbVO.Any()) ? x.AddressEsbVOList?.SearchCustomerAddressEsbVO.Select(y => new AddressEsbListResultData
                {
                    Address = y.Address,
                    PostCode = y.PostCode,
                    CellphoneNo = y.CellphoneNo,
                    AddressType = y.AddressType,
                    ProvinceCode = y.ProvinceCode,
                    CityName = y.CityName,
                    EparchyCode = y.EparchyCode,
                    Email = y.Email,
                    CreateChannel = y.CreateChannel,
                    UpdateChannel = y.UpdateChannel
                })?.ToList() : null,
                LegalLatinInfo = x.LegalLatinInfoVO,
                Cid = x.Cid,
                ApproveDate = x.ApproveDate,
                ApproveType = x.ApproveType,
                CreateBranchCode = x.CreateBranchCode,
                CreateDate = x.CreateDate,
                CreateTime = x.CreateTime,
                CustomerType = x.CustomerType,
                CellphoneNumber = x.CellphoneNumber,
                Shahab = x.Shahab,
                IsVerifiedCellPhoneNumber = x.IsVerifiedCellPhoneNumber.ToSafeBool(),
                CustomerGroup = x.CustomerGroup,
                UniversalId = x.UniversalId,
                OldAccountTypeNumber = x.OtherValues?.GetValue("oldAccountTypeNumber"),
            }).ToList());

            return customerListResultData;
        }
    }
}

