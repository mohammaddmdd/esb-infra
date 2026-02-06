using System.Collections.Generic;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.NationalCodeIbanMatchingVer02
{
    public class FlowTest : MediatorInitializer<Mediator.NationalCodeIbanMatchingVer02.Mediator>
    {
        public Mediator.NationalCodeDepositNumberMatchingVer02.End.Mediator MediatorEnd =>
            (Mediator.NationalCodeDepositNumberMatchingVer02.End.Mediator)Activator.
                CreateInstance(typeof(Mediator.NationalCodeDepositNumberMatchingVer02.End.Mediator));

        [Fact]
        public async Task Mediator_SuccessData()
        {

            DispatcherMessage.SetExtraValue("IbanAndAccountNumberList", new List<string> { "1.20.10.1008" });
            DispatcherMessage.SetExtraValue("DepositOrIbanNumber", "1.20.10.1008");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var iban = DispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN");
            Assert.True(iban == DispatcherMessage.GetExtraValue<string>("DepositOrIbanNumber"));
        }
        [Fact]
        public async Task Mediator_invalidAccountNumber_Unsuccess()
        {
            DispatcherMessage.SetExtraValue("IbanAndAccountNumberList", new List<string> { "1.20.10.1008" });
            DispatcherMessage.SetExtraValue("DepositOrIbanNumber", "1.207.10.7000");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1736", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_failed_FromPreviousMediator()
        {
            DispatcherMessage.SetExtraValue("EndpointMessage", new Message
            {
                RsCode = 1079,
                EnMessage = "The deposit's number is not valid.",
                FaMessage = "شماره سپرده نادرست است",
                Title = "InvalidDepositNumber"
            });
            DispatcherMessage.SetExtraValue("DepositOrIbanNumber", "1.207.10.7000");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1079", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        // Mediator End 
        [Fact]
        public async Task MediatorEnd_success()
        {
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.20.10071.2"",""Iban"":""IR580570000102000010071002"",""CreateDate"":""1397/09/12"",""LastChangeDate"":""1399/05/07-17:25.21.510"",""BesAmount"":1356717273.0,""BedAmount"":359060959.0,""BlockAmount"":0.0,""BlockDate"":""1398/12/15"",""StampCount"":""0"",""SignCount"":""0"",""SignDescription"":""توضيحات"",""CreateBranchCode"":""1"",""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},""ActualAmount"":997656314.0,""AvailableAmount"":997656314.0,""TrusteeBranchCode"":"""",""AccountType"":{""Code"":20,""Description"":""پس انداز جاري-""},""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},""AccountOwnershipType"":{""Code"":3,""Name"":""REAL_JOINT"",""Description"":""حقیقی مشترک""},""CustomerList"":[{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,""Address"":""محل کار - تهران - test - يکم -   پلاک 12"",""CustomerId"":""10025"",""PostCode"":""1234567890"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""02133445566"",""Email"":null,""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""test"",""EparchyCode"":""98746513"",""Cid"":""10025"",""ApproveDate"":""1399/08/22"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/08/24"",""CreateTime"":""11:35:20.023"",""CellphoneNumber"":""09121234567"",""Shahab"":""2125654"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""NationalCode"":""5300020788"",""FirstName"":""شيرين"",""LastName"":""افشين فر"",""BirthDate"":""1360/08/24"",""DeathStatus"":""ALIVE"",""DegreeType"":null,""FatherName"":""علي"",""GenderType"":""FEMALE"",""IdentificationNumber"":""1234"",""MarriageType"":""SINGLE"",""BirthCityCode"":""10000"",""BirthCityName"":""تهران"",""BirthCertificateSerialNumber"":""ا32699975"",""SerialNumber"":"""",""SeriNumber"":""ا32""},{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,""Address"":""محل سکونت - تهران - تهران - نياوران - مژده -   پلاک 4"",""CustomerId"":""10071"",""PostCode"":""1979636653"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""2533367082"",""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""10071"",""ApproveDate"":""1399/08/22"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/09/03"",""CreateTime"":""10:53:44.190"",""CellphoneNumber"":""09123068277"",""Shahab"":""1000000068505426"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""NationalCode"":""0068505426"",""FirstName"":""نيلوفر"",""LastName"":""خليلي"",""BirthDate"":""1363/07/28"",""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",""FatherName"":""بهروز"",""GenderType"":""FEMALE"",""IdentificationNumber"":""10615"",""MarriageType"":""MARRIED"",""BirthCityCode"":""10000"",""BirthCityName"":""تهران"",""BirthCertificateSerialNumber"":""ا11111111"",""SerialNumber"":"""",""SeriNumber"":""ا11""}]}}");
            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("CreateBranchCode : 1", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }

        [Fact]
        public async Task MediatorEnd_unSuccess()
        {
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":false,""RsCode"":1079,""Message"":""سپرده یافت نشد""}");
            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1079", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task MediatorEnd_EmptyExtraValue()
        {
            await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task MediatorEnd_ResponseModelChanged_FromLAstMediator()
        {
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,RsCode = ""تست"",""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.20.10071.2"",""Iban"":""IR580570000102000010071002"",""CreateDate"":""1397/09/12"",""LastChangeDate"":""1399/05/07-17:25.21.510"",""BesAmount"":1356717273.0,""BedAmount"":359060959.0,""BlockAmount"":0.0,""BlockDate"":""1398/12/15"",""StampCount"":""0"",""SignCount"":""0"",""SignDescription"":""توضيحات"",""CreateBranchCode"":""1"",""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},""ActualAmount"":997656314.0,""AvailableAmount"":997656314.0,""TrusteeBranchCode"":"""",""AccountType"":{""Code"":20,""Description"":""پس انداز جاري-""},""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},""AccountOwnershipType"":{""Code"":3,""Name"":""REAL_JOINT"",""Description"":""حقیقی مشترک""},""CustomerList"":[{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,""Address"":""محل کار - تهران - test - يکم -   پلاک 12"",""CustomerId"":""10025"",""PostCode"":""1234567890"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""02133445566"",""Email"":null,""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""test"",""EparchyCode"":""98746513"",""Cid"":""10025"",""ApproveDate"":""1399/08/22"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/08/24"",""CreateTime"":""11:35:20.023"",""CellphoneNumber"":""09121234567"",""Shahab"":""2125654"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""NationalCode"":""5300020788"",""FirstName"":""شيرين"",""LastName"":""افشين فر"",""BirthDate"":""1360/08/24"",""DeathStatus"":""ALIVE"",""DegreeType"":null,""FatherName"":""علي"",""GenderType"":""FEMALE"",""IdentificationNumber"":""1234"",""MarriageType"":""SINGLE"",""BirthCityCode"":""10000"",""BirthCityName"":""تهران"",""BirthCertificateSerialNumber"":""ا32699975"",""SerialNumber"":"""",""SeriNumber"":""ا32""},{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,""Address"":""محل سکونت - تهران - تهران - نياوران - مژده -   پلاک 4"",""CustomerId"":""10071"",""PostCode"":""1979636653"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""2533367082"",""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""10071"",""ApproveDate"":""1399/08/22"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/09/03"",""CreateTime"":""10:53:44.190"",""CellphoneNumber"":""09123068277"",""Shahab"":""1000000068505426"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""NationalCode"":""0068505426"",""FirstName"":""نيلوفر"",""LastName"":""خليلي"",""BirthDate"":""1363/07/28"",""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",""FatherName"":""بهروز"",""GenderType"":""FEMALE"",""IdentificationNumber"":""10615"",""MarriageType"":""MARRIED"",""BirthCityCode"":""10000"",""BirthCityName"":""تهران"",""BirthCertificateSerialNumber"":""ا11111111"",""SerialNumber"":"""",""SeriNumber"":""ا11""}]}}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await MediatorEnd.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
