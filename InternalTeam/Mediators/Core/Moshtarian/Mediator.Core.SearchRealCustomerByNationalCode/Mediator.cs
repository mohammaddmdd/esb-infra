using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;


namespace Mediator.Core.SearchRealCustomerByNationalCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var nationalCode = dispatcherMessage.GetExtraValue<string>("NationalCode");
                nationalCode = string.IsNullOrEmpty(nationalCode) ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>().NationalCode : nationalCode;

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                    <usecases  username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                        <usecase pattern=""search-customer-by-national-code-for-service.txt"" subsystem=""customer"" name=""search-customer-by-national-code-for-service"">
                            <request no=""1"">
                                <parameter key=""nationalCode"" value=""{nationalCode}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string resultData;
                dynamic serializeResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerResponseModel>());

                if (serializeResult is CustomerResponseModel customer)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", customer?.RsCode);
                    if (message.RsCode == 1)
                    {
                        if (customer?.SearchCustomerVOs?.AddressEsbVoList?.SearchCustomerAddressEsbVo != null && string.IsNullOrEmpty(customer?.SearchCustomerVOs?.Address))
                        {
                            var addressItem = customer?.SearchCustomerVOs?.AddressEsbVoList?.SearchCustomerAddressEsbVo.FirstOrDefault();
                            customer.SearchCustomerVOs.Address = addressItem?.Address;
                            customer.SearchCustomerVOs.PostCode = addressItem?.PostCode;
                            customer.SearchCustomerVOs.CellphoneNo = addressItem?.CellphoneNo;
                            customer.SearchCustomerVOs.ProvinceCode = addressItem?.ProvinceCode;
                            customer.SearchCustomerVOs.EparchyCode = addressItem?.EparchyCode;
                            customer.SearchCustomerVOs.CityName = addressItem?.CityName;
                            customer.SearchCustomerVOs.AddressType = addressItem?.AddressType;
                            customer.SearchCustomerVOs.Email = addressItem?.Email;
                            customer.SearchCustomerVOs.CreateChannel = addressItem?.CreateChannel;
                            customer.SearchCustomerVOs.UpdateChannel = addressItem?.UpdateChannel;
                        }
                        var options = dispatcherMessage.ApiOptions;
                        var bankName = options["BankName"].ToLower();
                        var searchRealCustomerByNationalCodeV2BankNames = options["SearchRealCustomerByNationalCodeV2BankNames"].ToLower().Split(',');
                        if (searchRealCustomerByNationalCodeV2BankNames.Any(item => string.Equals(item, bankName, StringComparison.CurrentCultureIgnoreCase)))
                        {
                            switch (customer?.SearchCustomerVOs?.CustomerType.ToLower())
                            {
                                case "legalcustomer":
                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            CustomerAddress = customer?.SearchCustomerVOs?.AddressEsbVoList?.SearchCustomerAddressEsbVo?.Select(item => new
                                            {
                                                Address = item.Address ?? string.Empty,
                                                PostCode = item.PostCode ?? string.Empty,
                                                CellphoneNo = item.CellphoneNo ?? string.Empty,
                                                ProvinceCode = item.ProvinceCode ?? string.Empty,
                                                EparchyCode = item.EparchyCode ?? string.Empty,
                                                CityName = item.CityName ?? string.Empty,
                                                AddressType = item.AddressType ?? string.Empty,
                                                Email = item.Email ?? string.Empty,
                                                CreateChannel = item.CreateChannel ?? string.Empty,
                                                UpdateChannel = item.UpdateChannel ?? string.Empty
                                            }).ToList(),
                                            // IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryName = customer?.SearchCustomerVOs?.RegisterCountryName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            InvalidActivityReason = customer?.SearchCustomerVOs?.InvalidActivityReason ?? string.Empty,
                                            NameDescPe = customer?.SearchCustomerVOs?.NameDescPe ?? string.Empty,
                                            RegisterNumber = customer?.SearchCustomerVOs?.RegisterNumber ?? string.Empty,
                                            NationalId = customer?.SearchCustomerVOs?.NationalId ?? string.Empty,
                                            RegisterDate = customer?.SearchCustomerVOs?.RegisterDate ?? string.Empty,
                                            RegisterLocation = customer?.SearchCustomerVOs?.RegisterLocation ?? string.Empty,
                                            State = customer?.SearchCustomerVOs?.State ?? string.Empty,
                                            CompanyActivity = customer?.SearchCustomerVOs?.CompanyActivity ?? string.Empty,
                                            CompanyType = customer?.SearchCustomerVOs?.CompanyType ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            CustomerSegmentCode = customer?.SearchCustomerVOs?.CustomerSegmentCode ?? string.Empty,
                                            CustomerSegmentValue = customer?.SearchCustomerVOs?.CustomerSegmentValue ?? string.Empty,
                                            CustomerActivityTypeCode = customer?.SearchCustomerVOs?.CustomerActivityTypeCode ?? string.Empty,
                                            CustomerZoneActivityValue = customer?.SearchCustomerVOs?.CustomerZoneActivityValue ?? string.Empty,
                                            CustomerZoneActivityCode = customer?.SearchCustomerVOs?.CustomerZoneActivityCode ?? string.Empty,
                                            StockStatusValue = customer?.SearchCustomerVOs?.StockStatusValue ?? string.Empty,
                                            RegisterLocationCode = customer?.SearchCustomerVOs?.RegisterLocationCode ?? string.Empty,
                                            Assets = customer?.SearchCustomerVOs?.Assets ?? string.Empty,
                                            EconomicalSectionName = customer?.SearchCustomerVOs?.EconomicalSectionName ?? string.Empty,
                                            EconomicalSectionCode = customer?.SearchCustomerVOs?.EconomicalSectionCode ?? string.Empty,
                                            EconomicalCode = customer?.SearchCustomerVOs?.EconomicalCode ?? string.Empty,
                                            LegalOwnerShipCode = customer?.SearchCustomerVOs?.LegalOwnerShipCode ?? string.Empty,
                                            LegalOwnerShipValue = customer?.SearchCustomerVOs?.LegalOwnerShipValue ?? string.Empty,
                                            FoundationNames = customer?.SearchCustomerVOs?.FoundationNames ?? string.Empty,
                                            ActivityStatusCode = customer?.SearchCustomerVOs?.ActivityStatusCode ?? string.Empty,
                                            ActivityStatusName = customer?.SearchCustomerVOs?.ActivityStatusName ?? string.Empty,
                                            CustomerActivityTypeValue = customer?.SearchCustomerVOs?.CustomerActivityTypeValue ?? string.Empty,
                                            LegalLatinInfo = new LegalLatinInfo
                                            {
                                                Name = customer?.SearchCustomerVOs?.LegalLatinInfo?.Name ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.LegalLatinInfo?.Address ?? string.Empty,
                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                        }
                                    }.ToJson();
                                    break;
                                case "foreignlegalcustomer":

                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            CustomerAddress = customer?.SearchCustomerVOs?.AddressEsbVoList?.SearchCustomerAddressEsbVo?.Select(item => new
                                            {
                                                Address = item.Address ?? string.Empty,
                                                PostCode = item.PostCode ?? string.Empty,
                                                CellphoneNo = item.CellphoneNo ?? string.Empty,
                                                ProvinceCode = item.ProvinceCode ?? string.Empty,
                                                EparchyCode = item.EparchyCode ?? string.Empty,
                                                CityName = item.CityName ?? string.Empty,
                                                AddressType = item.AddressType ?? string.Empty,
                                                Email = item.Email ?? string.Empty,
                                                CreateChannel = item.CreateChannel ?? string.Empty,
                                                UpdateChannel = item.UpdateChannel ?? string.Empty
                                            }).ToList(),
                                            IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryName = customer?.SearchCustomerVOs?.RegisterCountryName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            InvalidActivityReason = customer?.SearchCustomerVOs?.InvalidActivityReason ?? string.Empty,
                                            NameDescPe = customer?.SearchCustomerVOs?.NameDescPe ?? string.Empty,
                                            RegisterNumber = customer?.SearchCustomerVOs?.RegisterNumber ?? string.Empty,
                                            UniversalId = customer?.SearchCustomerVOs?.UniversalId ?? string.Empty,
                                            RegisterDate = customer?.SearchCustomerVOs?.RegisterDate ?? string.Empty,
                                            RegisterLocation = customer?.SearchCustomerVOs?.RegisterLocation ?? string.Empty,
                                            RegisterCountry = customer?.SearchCustomerVOs?.RegisterCountry ?? string.Empty,
                                            State = customer?.SearchCustomerVOs?.State ?? string.Empty,
                                            CompanyActivity = customer?.SearchCustomerVOs?.CompanyActivity ?? string.Empty,
                                            CompanyType = customer?.SearchCustomerVOs?.CompanyType ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            RegisterLocationCode = customer?.SearchCustomerVOs?.RegisterLocationCode ?? string.Empty,
                                            StockStatusValue = customer?.SearchCustomerVOs?.StockStatusValue ?? string.Empty,
                                            Assets = customer?.SearchCustomerVOs?.Assets ?? string.Empty,
                                            EconomicalSectionName = customer?.SearchCustomerVOs?.EconomicalSectionName ?? string.Empty,
                                            EconomicalSectionCode = customer?.SearchCustomerVOs?.EconomicalSectionCode ?? string.Empty,
                                            EconomicalCode = customer?.SearchCustomerVOs?.EconomicalCode ?? string.Empty,
                                            LegalOwnerShipCode = customer?.SearchCustomerVOs?.LegalOwnerShipCode ?? string.Empty,
                                            LegalOwnerShipValue = customer?.SearchCustomerVOs?.LegalOwnerShipValue ?? string.Empty,
                                            FoundationNames = customer?.SearchCustomerVOs?.FoundationNames ?? string.Empty,
                                            ActivityStatusCode = customer?.SearchCustomerVOs?.ActivityStatusCode ?? string.Empty,
                                            ActivityStatusName = customer?.SearchCustomerVOs?.ActivityStatusName ?? string.Empty,
                                            ResidentialStatusValue = customer?.SearchCustomerVOs?.ResidentialStatusValue ?? string.Empty,
                                            ResidentialStatusCode = customer?.SearchCustomerVOs?.ResidentialStatusCode ?? string.Empty,
                                            CustomerSegmentCode = customer?.SearchCustomerVOs?.CustomerSegmentCode ?? string.Empty,
                                            CustomerSegmentValue = customer?.SearchCustomerVOs?.CustomerSegmentValue ?? string.Empty,
                                            CustomerActivityTypeCode = customer?.SearchCustomerVOs?.CustomerActivityTypeCode ?? string.Empty,
                                            CustomerActivityTypeValue = customer?.SearchCustomerVOs?.CustomerActivityTypeValue ?? string.Empty,
                                            CustomerZoneActivityValue = customer?.SearchCustomerVOs?.CustomerZoneActivityValue ?? string.Empty,
                                            CustomerZoneActivityCode = customer?.SearchCustomerVOs?.CustomerZoneActivityCode ?? string.Empty,
                                            LegalLatinInfo = new LegalLatinInfo
                                            {
                                                Name = customer?.SearchCustomerVOs?.LegalLatinInfo?.Name ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.LegalLatinInfo?.Address ?? string.Empty,
                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                            ActivityType = new
                                            {
                                                Id = customer?.SearchCustomerVOs?.ActivityType?.Id ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ActivityType?.Code ?? string.Empty,
                                                Title = customer?.SearchCustomerVOs?.ActivityType?.Title ?? string.Empty,
                                            }
                                        }
                                    }.ToJson();

                                    break;
                                case "realcustomer":

                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            CustomerAddress = customer?.SearchCustomerVOs?.AddressEsbVoList?.SearchCustomerAddressEsbVo?.Select(item => new
                                            {
                                                Address = item.Address ?? string.Empty,
                                                PostCode = item.PostCode ?? string.Empty,
                                                CellphoneNo = item.CellphoneNo ?? string.Empty,
                                                ProvinceCode = item.ProvinceCode ?? string.Empty,
                                                EparchyCode = item.EparchyCode ?? string.Empty,
                                                CityName = item.CityName ?? string.Empty,
                                                AddressType = item.AddressType ?? string.Empty,
                                                Email = item.Email ?? string.Empty,
                                                CreateChannel = item.CreateChannel ?? string.Empty,
                                                UpdateChannel = item.UpdateChannel ?? string.Empty
                                            }).ToList(),
                                            // IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryName = customer?.SearchCustomerVOs?.RegisterCountryName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            FirstName = customer?.SearchCustomerVOs?.FirstName ?? string.Empty,
                                            LastName = customer?.SearchCustomerVOs?.LastName ?? string.Empty,
                                            FatherName = customer?.SearchCustomerVOs?.FatherName ?? string.Empty,
                                            NationalCode = customer?.SearchCustomerVOs?.NationalCode ?? string.Empty,
                                            BirthDate = customer?.SearchCustomerVOs?.BirthDate ?? string.Empty,
                                            IdentificationNumber = customer?.SearchCustomerVOs?.IdentificationNumber ?? string.Empty,
                                            SerialNumber = customer?.SearchCustomerVOs?.SerialNumber ?? string.Empty,
                                            SeriNumber = customer?.SearchCustomerVOs?.SeriNumber ?? string.Empty,
                                            GenderType = customer?.SearchCustomerVOs?.GenderType ?? string.Empty,
                                            DeathStatus = customer?.SearchCustomerVOs?.DeathStatus ?? string.Empty,
                                            DegreeType = customer?.SearchCustomerVOs?.DegreeType ?? string.Empty,
                                            BirthCertificateSerialNumber = customer?.SearchCustomerVOs?.BirthCertificateSerialNumber ?? string.Empty,
                                            BirthCityCode = customer?.SearchCustomerVOs?.BirthCityCode ?? string.Empty,
                                            BirthCityName = customer?.SearchCustomerVOs?.BirthCityName ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            MarriageDate = customer?.SearchCustomerVOs?.MarriageDate ?? string.Empty,
                                            DeathDate = customer?.SearchCustomerVOs?.DeathDate ?? string.Empty,
                                            MarriageType = customer?.SearchCustomerVOs?.MarriageType ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            BirthCountryCode = customer?.SearchCustomerVOs?.BirthCountryCode ?? string.Empty,
                                            //BirthCountryName = customer?.SearchCustomerVOs?.BirthCountryName ?? string.Empty,
                                            // LatinFirstName = customer?.SearchCustomerVOs?.LatinFirstName ?? string.Empty,
                                            // LatinLastName = customer?.SearchCustomerVOs?.LatinLastName ?? string.Empty,
                                            IsSecondary = customer?.SearchCustomerVOs?.IsSecondary ?? string.Empty,
                                            BirthCertificateIssueDate = customer?.SearchCustomerVOs?.BirthCertificateIssueDate ?? string.Empty,
                                            SerialTypeCode = customer?.SearchCustomerVOs?.SerialTypeCode ?? string.Empty,
                                            SerialTypeValue = customer?.SearchCustomerVOs?.SerialTypeValue ?? string.Empty,
                                            RegisterValue = customer?.SearchCustomerVOs?.RegisterValue ?? string.Empty,
                                            RegisterCode = customer?.SearchCustomerVOs?.RegisterCode ?? string.Empty,
                                            LiveStatus = customer?.SearchCustomerVOs?.LiveStatus ?? string.Empty,
                                            CustomerSegmentCode = customer?.SearchCustomerVOs?.CustomerSegmentCode ?? string.Empty,
                                            CustomerSegmentValue = customer?.SearchCustomerVOs?.CustomerSegmentValue ?? string.Empty,
                                            CustomerActivityTypeCode = customer?.SearchCustomerVOs?.CustomerActivityTypeCode ?? string.Empty,
                                            CustomerZoneActivityValue = customer?.SearchCustomerVOs?.CustomerZoneActivityValue ?? string.Empty,
                                            CustomerZoneActivityCode = customer?.SearchCustomerVOs?.CustomerZoneActivityCode ?? string.Empty,
                                            CustomerActivityTypeValue = customer?.SearchCustomerVOs?.CustomerActivityTypeValue ?? string.Empty,

                                            JobInfo = customer?.SearchCustomerVOs?.JobInfo?.JobInfoList?.Select(item => new
                                            {
                                                JobTypeValue = item.JobTypeValue ?? string.Empty,
                                                JobTypeCode = item.JobTypeCode ?? string.Empty,
                                                JobStatusValue = item.JobStatusValue ?? string.Empty,
                                                JobStatusCode = item.JobStatusCode ?? string.Empty,
                                                JobDescription = item.JobDescription ?? string.Empty,
                                            }).ToList(),
                                            RealLatinInfo = new RealLatinInfo
                                            {
                                                FatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.FatherName ?? string.Empty,
                                                FirstName = customer?.SearchCustomerVOs?.RealLatinInfo?.FirstName ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.RealLatinInfo?.Address ?? string.Empty,
                                                LastName = customer?.SearchCustomerVOs?.RealLatinInfo?.LastName ?? string.Empty,
                                                PassportNumber = customer?.SearchCustomerVOs?.RealLatinInfo?.PassportNumber ?? string.Empty,
                                                MotherName = customer?.SearchCustomerVOs?.RealLatinInfo?.MotherName ?? string.Empty,
                                                GrandFatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.GrandFatherName ?? string.Empty,

                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                        }
                                    }.ToJson();

                                    break;
                                case "foreignrealcustomer":
                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            DegreeType = customer?.SearchCustomerVOs?.DegreeType ?? string.Empty,
                                            BirthCertificateSerialNumber = customer?.SearchCustomerVOs?.BirthCertificateSerialNumber ?? string.Empty,
                                            CustomerAddress = customer?.SearchCustomerVOs?.AddressEsbVoList?.SearchCustomerAddressEsbVo?.Select(item => new
                                            {
                                                Address = item.Address ?? string.Empty,
                                                PostCode = item.PostCode ?? string.Empty,
                                                CellphoneNo = item.CellphoneNo ?? string.Empty,
                                                ProvinceCode = item.ProvinceCode ?? string.Empty,
                                                EparchyCode = item.EparchyCode ?? string.Empty,
                                                CityName = item.CityName ?? string.Empty,
                                                AddressType = item.AddressType ?? string.Empty,
                                                Email = item.Email ?? string.Empty,
                                                CreateChannel = item.CreateChannel ?? string.Empty,
                                                UpdateChannel = item.UpdateChannel ?? string.Empty
                                            }).ToList(),
                                            IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryName = customer?.SearchCustomerVOs?.RegisterCountryName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            FirstName = customer?.SearchCustomerVOs?.FirstName ?? string.Empty,
                                            LastName = customer?.SearchCustomerVOs?.LastName ?? string.Empty,
                                            FatherName = customer?.SearchCustomerVOs?.FatherName ?? string.Empty,
                                            NationalCode = customer?.SearchCustomerVOs?.NationalCode ?? string.Empty,
                                            UniversalId = customer?.SearchCustomerVOs?.UniversalId ?? string.Empty,
                                            BirthCountry = customer?.SearchCustomerVOs?.BirthCountry ?? string.Empty,
                                            LatinFirstName = customer?.SearchCustomerVOs?.LatinFirstName ?? string.Empty,
                                            LatinLastName = customer?.SearchCustomerVOs?.LatinLastName ?? string.Empty,
                                            BirthDate = customer?.SearchCustomerVOs?.BirthDate ?? string.Empty,
                                            IdentificationNumber = customer?.SearchCustomerVOs?.IdentificationNumber ?? string.Empty,
                                            DeathStatus = customer?.SearchCustomerVOs?.DeathStatus ?? string.Empty,
                                            SerialNumber = customer?.SearchCustomerVOs?.SerialNumber ?? string.Empty,
                                            SeriNumber = customer?.SearchCustomerVOs?.SeriNumber ?? string.Empty,
                                            GenderType = customer?.SearchCustomerVOs?.GenderType ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            BirthCityName = customer?.SearchCustomerVOs?.BirthCityName ?? string.Empty,
                                            BirthCityCode = customer?.SearchCustomerVOs?.BirthCityCode ?? string.Empty,
                                            MarriageDate = customer?.SearchCustomerVOs?.MarriageDate ?? string.Empty,
                                            MarriageType = customer?.SearchCustomerVOs?.MarriageType ?? string.Empty,
                                            IdentificationDocumentExpirationDate = customer?.SearchCustomerVOs?.IdentificationDocumentExpirationDate ?? string.Empty,
                                            IdentificationDocumentIssueDate = customer?.SearchCustomerVOs?.IdentificationDocumentIssueDate ?? string.Empty,
                                            IdentificationDocumentNumber = customer?.SearchCustomerVOs?.IdentificationDocumentNumber ?? string.Empty,
                                            IdentificationDocumentType = customer?.SearchCustomerVOs?.IdentificationDocumentType ?? string.Empty,
                                            BirthCountryCode = customer?.SearchCustomerVOs?.BirthCountryCode ?? string.Empty,
                                            BirthCountryName = customer?.SearchCustomerVOs?.BirthCountryName ?? string.Empty,
                                            DeathDate = customer?.SearchCustomerVOs?.DeathDate ?? string.Empty,
                                            CustomerSegmentCode = customer?.SearchCustomerVOs?.CustomerSegmentCode ?? string.Empty,
                                            CustomerSegmentValue = customer?.SearchCustomerVOs?.CustomerSegmentValue ?? string.Empty,
                                            CustomerActivityTypeCode = customer?.SearchCustomerVOs?.CustomerActivityTypeCode ?? string.Empty,
                                            CustomerZoneActivityValue = customer?.SearchCustomerVOs?.CustomerZoneActivityValue ?? string.Empty,
                                            CustomerZoneActivityCode = customer?.SearchCustomerVOs?.CustomerZoneActivityCode ?? string.Empty,
                                            BirthCertificateIssueDate = customer?.SearchCustomerVOs?.BirthCertificateIssueDate ?? string.Empty,
                                            SerialTypeCode = customer?.SearchCustomerVOs?.SerialTypeCode ?? string.Empty,
                                            SerialTypeValue = customer?.SearchCustomerVOs?.SerialTypeValue ?? string.Empty,
                                            IsSecondary = customer?.SearchCustomerVOs?.IsSecondary ?? string.Empty,
                                            RegisterValue = customer?.SearchCustomerVOs?.RegisterValue ?? string.Empty,
                                            RegisterCode = customer?.SearchCustomerVOs?.RegisterCode ?? string.Empty,
                                            LiveStatus = customer?.SearchCustomerVOs?.LiveStatus ?? string.Empty,
                                            ResidentialStatusValue = customer?.SearchCustomerVOs?.ResidentialStatusValue ?? string.Empty,
                                            ResidentialStatusCode = customer?.SearchCustomerVOs?.ResidentialStatusCode ?? string.Empty,
                                            CustomerActivityTypeValue = customer?.SearchCustomerVOs?.CustomerActivityTypeValue ?? string.Empty,
                                            JobInfo = customer?.SearchCustomerVOs?.JobInfo?.JobInfoList?.Select(item => new
                                            {
                                                JobTypeValue = item.JobTypeValue ?? string.Empty,
                                                JobTypeCode = item.JobTypeCode ?? string.Empty,
                                                JobStatusValue = item.JobStatusValue ?? string.Empty,
                                                JobStatusCode = item.JobStatusCode ?? string.Empty,
                                                JobDescription = item.JobDescription ?? string.Empty,
                                            }).ToList(),
                                            RealLatinInfo = new RealLatinInfo
                                            {
                                                FatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.FatherName ?? string.Empty,
                                                FirstName = customer?.SearchCustomerVOs?.RealLatinInfo?.FirstName ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.RealLatinInfo?.Address ?? string.Empty,
                                                LastName = customer?.SearchCustomerVOs?.RealLatinInfo?.LastName ?? string.Empty,
                                                PassportNumber = customer?.SearchCustomerVOs?.RealLatinInfo?.PassportNumber ?? string.Empty,
                                                MotherName = customer?.SearchCustomerVOs?.RealLatinInfo?.MotherName ?? string.Empty,
                                                GrandFatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.GrandFatherName ?? string.Empty,

                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                        }
                                    }.ToJson();

                                    break;
                                default:
                                    resultData = SetFailResponse(customer?.ErrorMessage, message.RsCode);
                                    break;
                            }
                        }
                        else
                        {
                            switch (customer?.SearchCustomerVOs?.CustomerType?.ToLower())
                            {
                                case "legalcustomer":
                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            InvalidActivityReason = customer?.SearchCustomerVOs?.InvalidActivityReason ?? string.Empty,
                                            NameDescPe = customer?.SearchCustomerVOs?.NameDescPe ?? string.Empty,
                                            RegisterNumber = customer?.SearchCustomerVOs?.RegisterNumber ?? string.Empty,
                                            NationalId = customer?.SearchCustomerVOs?.NationalId ?? string.Empty,
                                            RegisterDate = customer?.SearchCustomerVOs?.RegisterDate ?? string.Empty,
                                            RegisterLocation = customer?.SearchCustomerVOs?.RegisterLocation ?? string.Empty,
                                            State = customer?.SearchCustomerVOs?.State ?? string.Empty,
                                            CompanyActivity = customer?.SearchCustomerVOs?.CompanyActivity ?? string.Empty,
                                            CompanyType = customer?.SearchCustomerVOs?.CompanyType ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            CustomerSegmentCode = customer?.SearchCustomerVOs?.CustomerSegmentCode ?? string.Empty,
                                            CustomerSegmentValue = customer?.SearchCustomerVOs?.CustomerSegmentValue ?? string.Empty,
                                            CustomerActivityTypeCode = customer?.SearchCustomerVOs?.CustomerActivityTypeCode ?? string.Empty,
                                            CustomerZoneActivityValue = customer?.SearchCustomerVOs?.CustomerZoneActivityValue ?? string.Empty,
                                            CustomerZoneActivityCode = customer?.SearchCustomerVOs?.CustomerZoneActivityCode ?? string.Empty,
                                            StockStatusValue = customer?.SearchCustomerVOs?.StockStatusValue ?? string.Empty,
                                            RegisterLocationCode = customer?.SearchCustomerVOs?.RegisterLocationCode ?? string.Empty,
                                            Assets = customer?.SearchCustomerVOs?.Assets ?? string.Empty,
                                            EconomicalSectionName = customer?.SearchCustomerVOs?.EconomicalSectionName ?? string.Empty,
                                            EconomicalSectionCode = customer?.SearchCustomerVOs?.EconomicalSectionCode ?? string.Empty,
                                            EconomicalCode = customer?.SearchCustomerVOs?.EconomicalCode ?? string.Empty,
                                            LegalOwnerShipCode = customer?.SearchCustomerVOs?.LegalOwnerShipCode ?? string.Empty,
                                            LegalOwnerShipValue = customer?.SearchCustomerVOs?.LegalOwnerShipValue ?? string.Empty,
                                            FoundationNames = customer?.SearchCustomerVOs?.FoundationNames ?? string.Empty,
                                            ActivityStatusCode = customer?.SearchCustomerVOs?.ActivityStatusCode ?? string.Empty,
                                            ActivityStatusName = customer?.SearchCustomerVOs?.ActivityStatusName ?? string.Empty,
                                            LegalLatinInfo = new LegalLatinInfo
                                            {
                                                Name = customer?.SearchCustomerVOs?.LegalLatinInfo?.Name ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.LegalLatinInfo?.Address ?? string.Empty,
                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                        }
                                    }.ToJson();
                                    break;
                                case "foreignlegalcustomer":

                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            InvalidActivityReason = customer?.SearchCustomerVOs?.InvalidActivityReason ?? string.Empty,
                                            NameDescPe = customer?.SearchCustomerVOs?.NameDescPe ?? string.Empty,
                                            RegisterNumber = customer?.SearchCustomerVOs?.RegisterNumber ?? string.Empty,
                                            UniversalId = customer?.SearchCustomerVOs?.UniversalId ?? string.Empty,
                                            RegisterDate = customer?.SearchCustomerVOs?.RegisterDate ?? string.Empty,
                                            RegisterLocation = customer?.SearchCustomerVOs?.RegisterLocation ?? string.Empty,
                                            RegisterCountry = customer?.SearchCustomerVOs?.RegisterCountry ?? string.Empty,
                                            State = customer?.SearchCustomerVOs?.State ?? string.Empty,
                                            CompanyActivity = customer?.SearchCustomerVOs?.CompanyActivity ?? string.Empty,
                                            CompanyType = customer?.SearchCustomerVOs?.CompanyType ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            RegisterLocationCode = customer?.SearchCustomerVOs?.RegisterLocationCode ?? string.Empty,
                                            StockStatusValue = customer?.SearchCustomerVOs?.StockStatusValue ?? string.Empty,
                                            Assets = customer?.SearchCustomerVOs?.Assets ?? string.Empty,
                                            EconomicalSectionName = customer?.SearchCustomerVOs?.EconomicalSectionName ?? string.Empty,
                                            EconomicalSectionCode = customer?.SearchCustomerVOs?.EconomicalSectionCode ?? string.Empty,
                                            EconomicalCode = customer?.SearchCustomerVOs?.EconomicalCode ?? string.Empty,
                                            LegalOwnerShipCode = customer?.SearchCustomerVOs?.LegalOwnerShipCode ?? string.Empty,
                                            LegalOwnerShipValue = customer?.SearchCustomerVOs?.LegalOwnerShipValue ?? string.Empty,
                                            FoundationNames = customer?.SearchCustomerVOs?.FoundationNames ?? string.Empty,
                                            ActivityStatusCode = customer?.SearchCustomerVOs?.ActivityStatusCode ?? string.Empty,
                                            ActivityStatusName = customer?.SearchCustomerVOs?.ActivityStatusName ?? string.Empty,
                                            ResidentialStatusValue = customer?.SearchCustomerVOs?.ResidentialStatusValue ?? string.Empty,
                                            ResidentialStatusCode = customer?.SearchCustomerVOs?.ResidentialStatusCode ?? string.Empty,
                                            LegalLatinInfo = new LegalLatinInfo
                                            {
                                                Name = customer?.SearchCustomerVOs?.LegalLatinInfo?.Name ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.LegalLatinInfo?.Address ?? string.Empty,
                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                            ActivityType = new
                                            {
                                                Id = customer?.SearchCustomerVOs?.ActivityType?.Id ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ActivityType?.Code ?? string.Empty,
                                                Title = customer?.SearchCustomerVOs?.ActivityType?.Title ?? string.Empty,
                                            }
                                        }
                                    }.ToJson();

                                    break;
                                case "realcustomer":

                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            FirstName = customer?.SearchCustomerVOs?.FirstName ?? string.Empty,
                                            LastName = customer?.SearchCustomerVOs?.LastName ?? string.Empty,
                                            FatherName = customer?.SearchCustomerVOs?.FatherName ?? string.Empty,
                                            NationalCode = customer?.SearchCustomerVOs?.NationalCode ?? string.Empty,
                                            BirthDate = customer?.SearchCustomerVOs?.BirthDate ?? string.Empty,
                                            IdentificationNumber = customer?.SearchCustomerVOs?.IdentificationNumber ?? string.Empty,
                                            SerialNumber = customer?.SearchCustomerVOs?.SerialNumber ?? string.Empty,
                                            SeriNumber = customer?.SearchCustomerVOs?.SeriNumber ?? string.Empty,
                                            GenderType = customer?.SearchCustomerVOs?.GenderType ?? string.Empty,
                                            DeathStatus = customer?.SearchCustomerVOs?.DeathStatus ?? string.Empty,
                                            DegreeType = customer?.SearchCustomerVOs?.DegreeType ?? string.Empty,
                                            BirthCertificateSerialNumber = customer?.SearchCustomerVOs?.BirthCertificateSerialNumber ?? string.Empty,
                                            BirthCityCode = customer?.SearchCustomerVOs?.BirthCityCode ?? string.Empty,
                                            BirthCityName = customer?.SearchCustomerVOs?.BirthCityName ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            MarriageDate = customer?.SearchCustomerVOs?.MarriageDate ?? string.Empty,
                                            DeathDate = customer?.SearchCustomerVOs?.DeathDate ?? string.Empty,
                                            MarriageType = customer?.SearchCustomerVOs?.MarriageType ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            BirthCountryCode = customer?.SearchCustomerVOs?.BirthCountryCode ?? string.Empty,
                                            BirthCountryName = customer?.SearchCustomerVOs?.BirthCountryName ?? string.Empty,
                                            LatinFirstName = customer?.SearchCustomerVOs?.LatinFirstName ?? string.Empty,
                                            LatinLastName = customer?.SearchCustomerVOs?.LatinLastName ?? string.Empty,
                                            IsSecondary = customer?.SearchCustomerVOs?.IsSecondary ?? string.Empty,
                                            BirthCertificateIssueDate = customer?.SearchCustomerVOs?.BirthCertificateIssueDate ?? string.Empty,
                                            SerialTypeCode = customer?.SearchCustomerVOs?.SerialTypeCode ?? string.Empty,
                                            SerialTypeValue = customer?.SearchCustomerVOs?.SerialTypeValue ?? string.Empty,
                                            RegisterValue = customer?.SearchCustomerVOs?.RegisterValue ?? string.Empty,
                                            RegisterCode = customer?.SearchCustomerVOs?.RegisterCode ?? string.Empty,
                                            LiveStatus = customer?.SearchCustomerVOs?.LiveStatus ?? string.Empty,
                                            CustomerSegmentCode = customer?.SearchCustomerVOs?.CustomerSegmentCode ?? string.Empty,
                                            CustomerSegmentValue = customer?.SearchCustomerVOs?.CustomerSegmentValue ?? string.Empty,
                                            CustomerActivityTypeCode = customer?.SearchCustomerVOs?.CustomerActivityTypeCode ?? string.Empty,
                                            CustomerZoneActivityValue = customer?.SearchCustomerVOs?.CustomerZoneActivityValue ?? string.Empty,
                                            CustomerZoneActivityCode = customer?.SearchCustomerVOs?.CustomerZoneActivityCode ?? string.Empty,
                                            JobInfo = customer?.SearchCustomerVOs?.JobInfo?.JobInfoList?.Select(item => new
                                            {
                                                JobTypeValue = item.JobTypeValue ?? string.Empty,
                                                JobTypeCode = item.JobTypeCode ?? string.Empty,
                                                JobStatusValue = item.JobStatusValue ?? string.Empty,
                                                JobStatusCode = item.JobStatusCode ?? string.Empty,
                                                JobDescription = item.JobDescription ?? string.Empty,
                                            }).ToList(),
                                            RealLatinInfo = new RealLatinInfo
                                            {
                                                FatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.FatherName ?? string.Empty,
                                                FirstName = customer?.SearchCustomerVOs?.RealLatinInfo?.FirstName ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.RealLatinInfo?.Address ?? string.Empty,
                                                LastName = customer?.SearchCustomerVOs?.RealLatinInfo?.LastName ?? string.Empty,
                                                PassportNumber = customer?.SearchCustomerVOs?.RealLatinInfo?.PassportNumber ?? string.Empty,
                                                MotherName = customer?.SearchCustomerVOs?.RealLatinInfo?.MotherName ?? string.Empty,
                                                GrandFatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.GrandFatherName ?? string.Empty,

                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                        }
                                    }.ToJson();

                                    break;
                                case "foreignrealcustomer":
                                    resultData = new
                                    {
                                        message.RsCode,
                                        Message = message.FaMessage,
                                        IsSuccess = true,
                                        ResultData = new
                                        {
                                            Address = customer?.SearchCustomerVOs?.Address ?? string.Empty,
                                            PostCode = customer?.SearchCustomerVOs?.PostCode ?? string.Empty,
                                            CellphoneNo = customer?.SearchCustomerVOs?.CellphoneNo ?? string.Empty,
                                            ProvinceCode = customer?.SearchCustomerVOs?.ProvinceCode ?? string.Empty,
                                            EparchyCode = customer?.SearchCustomerVOs?.EparchyCode ?? string.Empty,
                                            CityName = customer?.SearchCustomerVOs?.CityName ?? string.Empty,
                                            Email = customer?.SearchCustomerVOs?.Email ?? string.Empty,
                                            AddressType = customer?.SearchCustomerVOs?.AddressType ?? string.Empty,
                                            Cid = customer?.SearchCustomerVOs?.Cid ?? string.Empty,
                                            Shahab = customer?.SearchCustomerVOs?.Shahab ?? string.Empty,
                                            ShahabServiceStatusCode = customer?.SearchCustomerVOs?.ShahabServiceStatusCode ?? string.Empty,
                                            ShahabServiceStatusValue = customer?.SearchCustomerVOs?.ShahabServiceStatusValue ?? string.Empty,
                                            CellphoneNumber = customer?.SearchCustomerVOs?.CellphoneNumber ?? string.Empty,
                                            ApproveDate = customer?.SearchCustomerVOs?.ApproveDate ?? string.Empty,
                                            CreateBranchCode = customer?.SearchCustomerVOs?.CreateBranchCode ?? string.Empty,
                                            CreateDate = customer?.SearchCustomerVOs?.CreateDate ?? string.Empty,
                                            CreateTime = customer?.SearchCustomerVOs?.CreateTime ?? string.Empty,
                                            IsPolitical = customer?.SearchCustomerVOs?.IsPolitical ?? string.Empty,
                                            ClubRank = new ClubRank
                                            {
                                                Value = customer?.SearchCustomerVOs?.ClubRank?.Value ?? string.Empty,
                                                Code = customer?.SearchCustomerVOs?.ClubRank?.Code ?? string.Empty,
                                                Id = customer?.SearchCustomerVOs?.ClubRank?.Id ?? string.Empty,
                                            },
                                            IsVerifiedCellPhoneNumber = customer?.SearchCustomerVOs?.IsVerifiedCellPhoneNumber ?? string.Empty,
                                            CustomerGroup = customer?.SearchCustomerVOs?.CustomerGroup ?? string.Empty,
                                            ContactNumber = customer?.SearchCustomerVOs?.ContactNumber ?? string.Empty,
                                            Nationality = customer?.SearchCustomerVOs?.Nationality ?? string.Empty,
                                            NationalityName = customer?.SearchCustomerVOs?.NationalityName ?? string.Empty,
                                            RegisterCountryIso = customer?.SearchCustomerVOs?.RegisterCountryIso ?? string.Empty,

                                            CustomerType = customer?.SearchCustomerVOs?.CustomerType ?? string.Empty,
                                            FirstName = customer?.SearchCustomerVOs?.FirstName ?? string.Empty,
                                            LastName = customer?.SearchCustomerVOs?.LastName ?? string.Empty,
                                            FatherName = customer?.SearchCustomerVOs?.FatherName ?? string.Empty,
                                            NationalCode = customer?.SearchCustomerVOs?.NationalCode ?? string.Empty,
                                            UniversalId = customer?.SearchCustomerVOs?.UniversalId ?? string.Empty,
                                            BirthCountry = customer?.SearchCustomerVOs?.BirthCountry ?? string.Empty,
                                            LatinFirstName = customer?.SearchCustomerVOs?.LatinFirstName ?? string.Empty,
                                            LatinLastName = customer?.SearchCustomerVOs?.LatinLastName ?? string.Empty,
                                            BirthDate = customer?.SearchCustomerVOs?.BirthDate ?? string.Empty,
                                            IdentificationNumber = customer?.SearchCustomerVOs?.IdentificationNumber ?? string.Empty,
                                            DeathStatus = customer?.SearchCustomerVOs?.DeathStatus ?? string.Empty,
                                            SerialNumber = customer?.SearchCustomerVOs?.SerialNumber ?? string.Empty,
                                            SeriNumber = customer?.SearchCustomerVOs?.SeriNumber ?? string.Empty,
                                            GenderType = customer?.SearchCustomerVOs?.GenderType ?? string.Empty,
                                            CustomerNumber = customer?.SearchCustomerVOs?.CustomerId ?? string.Empty,
                                            ValidateCustomer = customer?.SearchCustomerVOs?.ValidateCustomer ?? string.Empty,
                                            ApproveType = customer?.SearchCustomerVOs?.ApproveType ?? string.Empty,
                                            BirthCityName = customer?.SearchCustomerVOs?.BirthCityName ?? string.Empty,
                                            BirthCityCode = customer?.SearchCustomerVOs?.BirthCityCode ?? string.Empty,
                                            MarriageDate = customer?.SearchCustomerVOs?.MarriageDate ?? string.Empty,
                                            MarriageType = customer?.SearchCustomerVOs?.MarriageType ?? string.Empty,
                                            IdentificationDocumentExpirationDate = customer?.SearchCustomerVOs?.IdentificationDocumentExpirationDate ?? string.Empty,
                                            IdentificationDocumentIssueDate = customer?.SearchCustomerVOs?.IdentificationDocumentIssueDate ?? string.Empty,
                                            IdentificationDocumentNumber = customer?.SearchCustomerVOs?.IdentificationDocumentNumber ?? string.Empty,
                                            IdentificationDocumentType = customer?.SearchCustomerVOs?.IdentificationDocumentType ?? string.Empty,
                                            BirthCountryCode = customer?.SearchCustomerVOs?.BirthCountryCode ?? string.Empty,
                                            BirthCountryName = customer?.SearchCustomerVOs?.BirthCountryName ?? string.Empty,
                                            DeathDate = customer?.SearchCustomerVOs?.DeathDate ?? string.Empty,
                                            CustomerSegmentCode = customer?.SearchCustomerVOs?.CustomerSegmentCode ?? string.Empty,
                                            CustomerSegmentValue = customer?.SearchCustomerVOs?.CustomerSegmentValue ?? string.Empty,
                                            CustomerActivityTypeCode = customer?.SearchCustomerVOs?.CustomerActivityTypeCode ?? string.Empty,
                                            CustomerZoneActivityValue = customer?.SearchCustomerVOs?.CustomerZoneActivityValue ?? string.Empty,
                                            CustomerZoneActivityCode = customer?.SearchCustomerVOs?.CustomerZoneActivityCode ?? string.Empty,
                                            BirthCertificateIssueDate = customer?.SearchCustomerVOs?.BirthCertificateIssueDate ?? string.Empty,
                                            SerialTypeCode = customer?.SearchCustomerVOs?.SerialTypeCode ?? string.Empty,
                                            SerialTypeValue = customer?.SearchCustomerVOs?.SerialTypeValue ?? string.Empty,
                                            IsSecondary = customer?.SearchCustomerVOs?.IsSecondary ?? string.Empty,
                                            RegisterValue = customer?.SearchCustomerVOs?.RegisterValue ?? string.Empty,
                                            RegisterCode = customer?.SearchCustomerVOs?.RegisterCode ?? string.Empty,
                                            LiveStatus = customer?.SearchCustomerVOs?.LiveStatus ?? string.Empty,
                                            ResidentialStatusValue = customer?.SearchCustomerVOs?.ResidentialStatusValue ?? string.Empty,
                                            ResidentialStatusCode = customer?.SearchCustomerVOs?.ResidentialStatusCode ?? string.Empty,
                                            JobInfo = customer?.SearchCustomerVOs?.JobInfo?.JobInfoList?.Select(item => new
                                            {
                                                JobTypeValue = item.JobTypeValue ?? string.Empty,
                                                JobTypeCode = item.JobTypeCode ?? string.Empty,
                                                JobStatusValue = item.JobStatusValue ?? string.Empty,
                                                JobStatusCode = item.JobStatusCode ?? string.Empty,
                                                JobDescription = item.JobDescription ?? string.Empty,
                                            }).ToList(),
                                            RealLatinInfo = new RealLatinInfo
                                            {
                                                FatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.FatherName ?? string.Empty,
                                                FirstName = customer?.SearchCustomerVOs?.RealLatinInfo?.FirstName ?? string.Empty,
                                                Address = customer?.SearchCustomerVOs?.RealLatinInfo?.Address ?? string.Empty,
                                                LastName = customer?.SearchCustomerVOs?.RealLatinInfo?.LastName ?? string.Empty,
                                                PassportNumber = customer?.SearchCustomerVOs?.RealLatinInfo?.PassportNumber ?? string.Empty,
                                                MotherName = customer?.SearchCustomerVOs?.RealLatinInfo?.MotherName ?? string.Empty,
                                                GrandFatherName = customer?.SearchCustomerVOs?.RealLatinInfo?.GrandFatherName ?? string.Empty,

                                            },
                                            IdentificationDocInfo = customer?.SearchCustomerVOs?.IdentificationDocInfo?.IdentificationDocInfoVO?.Select(item => new
                                            {
                                                IdentificationDocsTypeValue = item.IdentificationDocsTypeValue ?? string.Empty,
                                                IdentificationDocsTypeCode = item.IdentificationDocsTypeCode ?? string.Empty,
                                                IdentificationDocInfoId = item.IdentificationDocInfoId ?? string.Empty,
                                                IdentificationDocsType = item.IdentificationDocsType ?? string.Empty,
                                            }).ToList(),
                                        }
                                    }.ToJson();

                                    break;
                                default:
                                    resultData = SetFailResponse(customer?.ErrorMessage, message.RsCode);
                                    break;
                            }
                        }
                    }
                    else
                        resultData = SetFailResponse(customer?.ErrorMessage, message.RsCode);
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    resultData = SetFailResponse(string.IsNullOrEmpty(model.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                }

                dispatcherMessage.SetExtraValue("ResultData", resultData);
                dispatcherMessage.EndPointResponse = resultData;
                var useInStep = dispatcherMessage.GetExtraValue<bool>("useInStep");
                if (useInStep)
                {
                    dispatcherMessage.FlowState = true;
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.SearchCustomerAddress.End");
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static string SetFailResponse(string errorMessage, int rscode)
        {
            return new
            {
                RsCode = rscode,
                Message = errorMessage,
                IsSuccess = false
            }.ToJson();
        }
    }
}