using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryBlockResult
{
    public class MediateInflow : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Mediator>
    {
        public MediateInflow()
        {
            DispatcherMessage.MediatorNamespaces.Clear();
            DispatcherMessage.MediatorNamespaces.Add("MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT");
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidStatusCode_ThrowsException()
        {
            try
            {
                DispatcherMessage.IsSuccessStatusCode = false;
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(0, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountInfoResponse_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue("AccountInfoResponse", string.Empty);                                             
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(0, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountInfoResultSEPAH_ThrowsException()
        {
            try
            {
                DispatcherMessage.ApiOptions["BankName"] = "PASARGAD";
                var response = "{\"IsSuccess\":false,\"RsCode\":1128,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", false);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(4, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountInfoResult_ThrowsException()
        {
            try
            {
                DispatcherMessage.ApiOptions["BankName"] = "PASARGAD";
                var response = "{\"IsSuccess\":false,\"RsCode\":0,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", false);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(0, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidPersonTypeMatchesWithAccountOwnershipType_ThrowsException()
        {
            try
            {                
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":2,\"PersonCode\":\"0011501111\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", false);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(19, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountStatusCode_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("AccountStatusCode", "9");
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(13, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        
        [Fact]
        public async Task MediateInFlow_GenerateInvalidIsRial_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", false);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(12, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidPersonCode_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"00115011112\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", true);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(6, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAvailableAmount_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":0.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", true);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(15, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidValidateAccountLegalCustomer_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":2,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"LegalCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"00115011112\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":2,\"PersonCode\":\"00115011112\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", true);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(0, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidValidateAccountForeignLegalCustomer_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":971056118.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":2,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"ForeignLegalCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"00115011112\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":3,\"PersonCode\":\"00115011112\",\"BlockAmounts\":1.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", true);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(0, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountAvailableAmount_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":1000.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":10000.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":false,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", true);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(15, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountAvailableAmountIsReal_ThrowsException()
        {
            try
            {
                var response = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"ResultData\":{\"AccountNum\":\"10.2010.248\",\"Iban\":\"IR530570000102000002010004\",\"CreateDate\":\"1397/11/03\",\"LastChangeDate\":\"1401/01/28-11:56.59.461\",\"BesAmount\":971096218.0,\"BedAmount\":40100.0,\"BlockAmount\":67.0,\"BlockDate\":\"1401/01/28\",\"StampCount\":\"0\",\"SignCount\":\"0\",\"SignDescription\":\"\",\"CreateBranchCode\":\"10\",\"RightOfWithdrawalType\":{\"Code\":0,\"Name\":\"NO_VALUE\",\"Description\":\"بدون مقدار\"},\"ActualAmount\":971056185.0,\"AvailableAmount\":1000.0,\"TrusteeBranchCode\":\"10\",\"AccountType\":{\"Code\":20,\"Description\":\"پس انداز  جاري-م\"},\"AccountStatus\":{\"Code\":0,\"Name\":\"NORMAL\",\"Description\":\"فعال\"},\"AccountOwnershipType\":{\"Code\":1,\"Name\":\"REAL_IRANIAN\",\"Description\":\"حقیقی ایرانی\"},\"CustomerList\":[{\"CustomerType\":\"RealCustomer\",\"Address\":\"محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1\",\"CustomerId\":\"2010\",\"PostCode\":\"1915718181\",\"State\":null,\"ValidateCustomer\":\"NOTSENDED\",\"CellphoneNo\":\"2533367082\",\"Email\":\"elhamkhodabandelu@gmail.com\",\"AddressType\":\"HOME\",\"ProvinceCode\":\"08\",\"CityName\":\"تهران\",\"EparchyCode\":\"10000\",\"Cid\":\"2010\",\"ApproveDate\":\"1401/01/30\",\"ApproveType\":\"MANUALLY\",\"CreateBranchCode\":\"1\",\"CreateDate\":\"1397/08/23\",\"CreateTime\":\"14:35:10.252\",\"CellphoneNumber\":\"09129505165\",\"Shahab\":\"3000000304339327\",\"NameDescPe\":null,\"CompanyActivity\":null,\"CompanyType\":null,\"NationalId\":null,\"RegisterDate\":null,\"RegisterNumber\":null,\"RegisterLocation\":null,\"RegisterCountry\":null,\"UniversalId\":null,\"Name\":null,\"NationalCode\":\"0011501111\",\"FirstName\":\"elhaaam\",\"LastName\":\"بندخااداا\",\"BirthDate\":\"1371/12/08\",\"DeathStatus\":\"ALIVE\",\"DegreeType\":null,\"FatherName\":\"يحسم\",\"GenderType\":\"FEMALE\",\"IdentificationNumber\":\"0\",\"MarriageType\":\"SINGLE\",\"BirthCityCode\":\"10000\",\"BirthCityName\":\"تهران\",\"BirthCertificateSerialNumber\":\"د22654822\",\"SerialNumber\":\"654822\",\"SeriNumber\":\"د22\",\"IdentificationDocumentIssueDate\":null,\"IdentificationDocumentExpirationDate\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"BirthCountry\":null,\"Nationality\":\"IRN\",\"LatinFirstName\":null,\"LatinLastName\":null}],\"CustomerPortions\":[{\"CustomerNumber\":\"2010\",\"Portion\":100}]}}";
                var outputRequest = "{\"AccountNumber\":\"530570000102000002010004\",\"Password\":\"-\",\"Organization\":2,\"LetterNumber\":\"0123456789988830\",\"DepositNumber\":\"530570000102000002010004\",\"PersonType\":1,\"PersonCode\":\"0011501111\",\"BlockAmounts\":10000.0,\"DeadlineDate\":\"1401/01/30\",\"IsReal\":true,\"SwiftCode\":\"IRR\",\"LetterTitle\":\"JudiciaryAccountBlock\",\"Haspassword\":false,\"LetterCause\":\"judicialOrder\",\"LetterDate\":\"1401/01/30\",\"LetterReceiptDate\":\"1401/01/30\",\"TransactionId\":null,\"BlockPort\":1,\"LetterContext\":\"-\",\"ContextImage\":\"-\"}";
                DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest);
                DispatcherMessage.SetExtraValue("AccountInfoResponse", response);
                DispatcherMessage.SetExtraValue("IsRial", true);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(15, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
    }
}
