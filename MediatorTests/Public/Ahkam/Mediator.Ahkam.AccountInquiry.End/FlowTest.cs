using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ahkam.AccountInquiry.End
{
    public class FlowTest : MediatorInitializer<global::Mediator.Ahkam.AccountInquiry.End.Mediator>
    {
        public Mediator.Ahkam.AccountInquiry.Start.Mediator MediatorStart => (Mediator.Ahkam.AccountInquiry.Start.Mediator)Activator.CreateInstance(typeof(Mediator.Ahkam.AccountInquiry.Start.Mediator));

        public Mediator.Ahkam.GetAccountInfo.Mediator MediatorGetAccountInfo => (Mediator.Ahkam.GetAccountInfo.Mediator)Activator.CreateInstance(typeof(Mediator.Ahkam.GetAccountInfo.Mediator));

        [Fact]
        public async Task Mediator_validData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :1 , 
	        ""AccountNumber"" :""390570000112010000002001"", 
	        ""PersonType"": 2, 
	        ""PersonCode"" :""01234567890"", 
	        ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",""LastChangeDate"":""1399/07/14-15:29.41.715"",""BesAmount"":1744740587214.0,""BedAmount"":2004484386928.0,""BlockAmount"":2024.0,""BlockDate"":""1399/07/14"",""StampCount"":""0"",""SignCount"":""0"",""SignDescription"":""توضيحات"",""CreateBranchCode"":""1"",""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},""ActualAmount"":259743801738.0,""AvailableAmount"":259743799714.0,""TrusteeBranchCode"":"""",""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},""AccountOwnershipType"":{""Code"":2,""Name"":""LEGAL"",""Description"":""حقوقی""},""CustomerList"":[{""CustomerType"":""LegalCustomer"",""OwnerPercent"":0,""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",""CustomerId"":""10000002"",""PostCode"":""1254896574"",""State"":""فعال"",""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""09121234567"",""Email"":""bankpasargad@gmail.com"",""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""10000002"",""ApproveDate"":""1399/07/29"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""****"",""Shahab"":""2000010102946952"",""NameDescPe"":""بانک پاسارگاد"",""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی -:;null;null;null;#&#034;[]{}“ssssssssss111111"",""NationalId"":""01234567890"",""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254300"",""RegisterLocation"":""تهران"",""NationalCode"":null,""FirstName"":null,""LastName"":null,""BirthDate"":null,""DeathStatus"":null,""DegreeType"":null,""FatherName"":null,""GenderType"":null,""IdentificationNumber"":null,""MarriageType"":null,""BirthCityCode"":null,""BirthCityName"":null,""BirthCertificateSerialNumber"":null,""SerialNumber"":null,""SeriNumber"":null},{""CustomerType"":""RealCustomer"",""OwnerPercent"":0,""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""09121234567"",""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",""ApproveDate"":""1399/07/29"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09121234567"",""Shahab"":""1111111111111111"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""NationalCode"":""9876543210"",""FirstName"":""شيوا"",""LastName"":""طالب زاده"",""BirthDate"":""1396/12/10"",""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",""FatherName"":""احمد"",""GenderType"":""FEMALE"",""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":"""",""SeriNumber"":""ا23""}],""CustomerPortions"":[{""CustomerNumber"":""10000002"",""Portion"":99},{""CustomerNumber"":""100"",""Portion"":1}]}}");
            DispatcherMessage.SetExtraValue("IsRial", true);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("PersonCode : 01234567890", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyResponseFromCore_Unsuccess()
        {
            DispatcherMessage.SetExtraValue("AccountInfoResponse", "");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InactiveAccount_Fail()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :1 , 
	        ""AccountNumber"" :""390570000112010000002001"", 
	        ""PersonType"": 2, 
	        ""PersonCode"" :""01234567890"", 
	        ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",""LastChangeDate"":""1399/07/14-15:29.41.715"",""BesAmount"":1744740587214.0,""BedAmount"":2004484386928.0,""BlockAmount"":2024.0,""BlockDate"":""1399/07/14"",""StampCount"":""0"",""SignCount"":""0"",""SignDescription"":""توضيحات"",""CreateBranchCode"":""1"",""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},""ActualAmount"":259743801738.0,""AvailableAmount"":259743799714.0,""TrusteeBranchCode"":"""",""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},""AccountStatus"":{""Code"":2,""Name"":""NORMAL"",""Description"":""راکد""},""AccountOwnershipType"":{""Code"":2,""Name"":""LEGAL"",""Description"":""حقوقی""},""CustomerList"":[{""CustomerType"":""LegalCustomer"",""OwnerPercent"":0,""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",""CustomerId"":""10000002"",""PostCode"":""1254896574"",""State"":""غیرفعال"",""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""09121234567"",""Email"":""bankpasargad@gmail.com"",""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""10000002"",""ApproveDate"":""1399/07/29"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""****"",""Shahab"":""2000010102946952"",""NameDescPe"":""بانک پاسارگاد"",""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی -:;null;null;null;#&#034;[]{}“ssssssssss111111"",""NationalId"":""01234567890"",""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254300"",""RegisterLocation"":""تهران"",""NationalCode"":null,""FirstName"":null,""LastName"":null,""BirthDate"":null,""DeathStatus"":null,""DegreeType"":null,""FatherName"":null,""GenderType"":null,""IdentificationNumber"":null,""MarriageType"":null,""BirthCityCode"":null,""BirthCityName"":null,""BirthCertificateSerialNumber"":null,""SerialNumber"":null,""SeriNumber"":null},{""CustomerType"":""RealCustomer"",""OwnerPercent"":0,""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""09121234567"",""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",""ApproveDate"":""1399/07/29"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09121234567"",""Shahab"":""1111111111111111"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""NationalCode"":""9876543210"",""FirstName"":""شيوا"",""LastName"":""طالب زاده"",""BirthDate"":""1396/12/10"",""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",""FatherName"":""احمد"",""GenderType"":""FEMALE"",""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":"""",""SeriNumber"":""ا23""}],""CustomerPortions"":[{""CustomerNumber"":""10000002"",""Portion"":99},{""CustomerNumber"":""100"",""Portion"":1}]}}");
            DispatcherMessage.SetExtraValue("IsRial", true);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorMessage : شناسه فرد اعلام شده غیرفعال می باشد", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_IsNotAccountOwner_Fail()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :1 , 
	        ""AccountNumber"" :""390570000112010000002001"", 
	        ""PersonType"": 1, 
	        ""PersonCode"" :""0123456778"", 
	        ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",""LastChangeDate"":""1399/07/14-15:29.41.715"",""BesAmount"":1744740587214.0,""BedAmount"":2004484386928.0,""BlockAmount"":2024.0,""BlockDate"":""1399/07/14"",""StampCount"":""0"",""SignCount"":""0"",""SignDescription"":""توضيحات"",""CreateBranchCode"":""1"",""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},""ActualAmount"":259743801738.0,""AvailableAmount"":259743799714.0,""TrusteeBranchCode"":"""",""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},""AccountOwnershipType"":{""Code"":1,""Name"":""LEGAL"",""Description"":""حقوقی""},""CustomerList"":[{""CustomerType"":""LegalCustomer"",""OwnerPercent"":0,""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",""CustomerId"":""10000002"",""PostCode"":""1254896574"",""State"":""غیرفعال"",""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""09121234567"",""Email"":""bankpasargad@gmail.com"",""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""10000002"",""ApproveDate"":""1399/07/29"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""****"",""Shahab"":""2000010102946952"",""NameDescPe"":""بانک پاسارگاد"",""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی -:;null;null;null;#&#034;[]{}“ssssssssss111111"",""NationalId"":""01234567890"",""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254300"",""RegisterLocation"":""تهران"",""NationalCode"":null,""FirstName"":null,""LastName"":null,""BirthDate"":null,""DeathStatus"":null,""DegreeType"":null,""FatherName"":null,""GenderType"":null,""IdentificationNumber"":null,""MarriageType"":null,""BirthCityCode"":null,""BirthCityName"":null,""BirthCertificateSerialNumber"":null,""SerialNumber"":null,""SeriNumber"":null},{""CustomerType"":""RealCustomer"",""OwnerPercent"":0,""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""09121234567"",""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",""ApproveDate"":""1399/07/29"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09121234567"",""Shahab"":""1111111111111111"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""NationalCode"":""9876543210"",""FirstName"":""شيوا"",""LastName"":""طالب زاده"",""BirthDate"":""1396/12/10"",""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",""FatherName"":""احمد"",""GenderType"":""FEMALE"",""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":"""",""SeriNumber"":""ا23""}],""CustomerPortions"":[{""CustomerNumber"":""10000002"",""Portion"":99},{""CustomerNumber"":""100"",""Portion"":1}]}}");
            DispatcherMessage.SetExtraValue("IsRial", true);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :7", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_UnsuccessResultFromCore_ErrorResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :1 , 
	        ""AccountNumber"" :""390570000112010000002001"", 
	        ""PersonType"": 1, 
	        ""PersonCode"" :""0123456778"", 
	        ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":false,""RsCode"":1128,""Message"":""حساب وجود ندارد."",""ResultData"":null}");
            DispatcherMessage.ApiOptions.Add("BankName", "Pasargad");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :4", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task allvalidaData_successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :1 , 
	        ""AccountNumber"" :""390570000112010000002001"", 
	        ""PersonType"": 2, 
	        ""PersonCode"" :""10102946956"", 
	        ""IsReal"" :true}");
            await MediatorStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var iban = DispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN");

            Assert.Equal("IR390570000112010000002001", iban);
        }

        [Fact]
        public async Task InvalidPersonCode_Get6()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :1 , 
	        ""AccountNumber"" :""390570000112010000002001"", 
	        ""PersonType"": 1, 
	        ""PersonCode"" :""101029469"", 
	        ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",""LastChangeDate"":""1400/09/24-13:18.07.328"",""BesAmount"":2004484390812.0,""BedAmount"":2004484390859.0,""BlockAmount"":259743802999.0,""BlockDate"":""1400/09/24"",""StampCount"":""0"",""SignCount"":""0"",""SignDescription"":"""",""CreateBranchCode"":""1"",""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},""ActualAmount"":259743803046.0,""AvailableAmount"":0.0,""TrusteeBranchCode"":""201"",""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},""AccountStatus"":{""Code"":8,""Name"":""IDEL"",""Description"":""راکد""},""AccountOwnershipType"":{""Code"":1,""Name"":""LEGAL_IRANIAN"",""Description"":""حقوقی ایرانی""},""CustomerList"":[{""CustomerType"":""LegalCustomer"",""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",""CustomerId"":""10000002"",""PostCode"":""1254896574"",""State"":""1"",""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""24597777"",""Email"":""bankpasargad@gmail.com"",""AddressType"":""OTHER"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""10000002"",""ApproveDate"":""1400/09/24"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""09193162907"",""Shahab"":"""",""NameDescPe"":""س پاباگاناارانک"",""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی -:;null;null;null;#&#034;[]{}“ssssssssss111111"",""NationalId"":""61740239472"",""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254301"",""RegisterLocation"":""تهران"",""RegisterCountry"":null,""UniversalId"":null,""Name"":null,""NationalCode"":null,""FirstName"":null,""LastName"":null,""BirthDate"":null,""DeathStatus"":null,""DegreeType"":null,""FatherName"":null,""GenderType"":null,""IdentificationNumber"":null,""MarriageType"":null,""BirthCityCode"":null,""BirthCityName"":null,""BirthCertificateSerialNumber"":null,""SerialNumber"":null,""SeriNumber"":null,""IdentificationDocumentIssueDate"":null,""IdentificationDocumentExpirationDate"":null,""IdentificationDocumentNumber"":null,""IdentificationDocumentType"":null,""BirthCountry"":null,""Nationality"":null,""LatinFirstName"":null,""LatinLastName"":null},{""CustomerType"":""RealCustomer"",""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""02177885656"",""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",""ApproveDate"":""1400/09/24"",""ApproveType"":""MANUALLY"",""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09019108977"",""Shahab"":""11111"",""NameDescPe"":null,""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,""RegisterCountry"":null,""UniversalId"":null,""Name"":null,""NationalCode"":""0430508832"",""FirstName"":""شيوا"",""LastName"":""طالب زاده لطفا تغيير داده نشود"",""BirthDate"":""1366/12/10"",""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",""FatherName"":""احمد"",""GenderType"":""FEMALE"",""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":""326598"",""SeriNumber"":""ا23"",""IdentificationDocumentIssueDate"":null,""IdentificationDocumentExpirationDate"":null,""IdentificationDocumentNumber"":null,""IdentificationDocumentType"":null,""BirthCountry"":null,""Nationality"":null,""LatinFirstName"":null,""LatinLastName"":null}],""CustomerPortions"":[{""CustomerNumber"":""10000002"",""Portion"":99},{""CustomerNumber"":""100"",""Portion"":1}]}}");
            DispatcherMessage.SetExtraValue("IsRial", true);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("ErrorCode :6", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task InvalidOrgonization_Get1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :4 , 
	        ""AccountNumber"" :""390570000112010000002001"", 
	        ""PersonType"": 1, 
	        ""PersonCode"" :""10102946956"", 
	        ""IsReal"" :true}");
            await MediatorStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task IsRealFalse_GenerateFakeResponse()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""LetterNumber"":""0123456789987654"", 
    ""Organization"" :1, 
    ""AccountNumber"" :""190570020102000011639003"", 
    ""PersonType"":1, 
    ""PersonCode"" :""5399896011"", 
    ""IsReal"" :false
}");
            await MediatorStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await MediatorGetAccountInfo.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.AccountVO>
  <accNum>201.20.11639.3</accNum>
  <iban>IR190570020102000011639003</iban>
  <accountType>
    <description>پس انداز جاري-م</description>
    <code>20</code>
  </accountType>
  <createDate>1399/10/01</createDate>
  <accountStatus>
    <name>NORMAL</name>
    <description>فعال</description>
    <code>0</code>
  </accountStatus>
  <lastChangeDate>1400/04/19-11:17.13.092</lastChangeDate>
  <actualAmount>4798878</actualAmount>
  <availableAmount>1798643</availableAmount>
  <besAmount>173234963</besAmount>
  <bedAmount>171436320</bedAmount>
  <blockAmount>3000235</blockAmount>
  <blockDate>1400/04/07</blockDate>
  <stampCount>0</stampCount>
  <signCount>0</signCount>
  <signDescription></signDescription>
  <accountOwnershipType>
    <name>LEGAL</name>
    <description>حقوقی</description>
    <code>1</code>
  </accountOwnershipType>
  <createBranchCode>201</createBranchCode>
  <customerList>
    <com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO>
      <address>محل کارخانه - آذربايجان شرقي - آمستردام - شريعتي -   پلاک 23</address>
      <customerId>11639</customerId>
      <nameDescPe>سفارت دانمارک</nameDescPe>
      <postCode>5665854258</postCode>
      <registerDate>1391/02/13</registerDate>
      <registerNumber>123456</registerNumber>
      <registerLocation>خارج از کشور</registerLocation>
      <state>فعال</state>
      <validateCustomer>NOTSENDED</validateCustomer>
      <registerCountry>54899</registerCountry>
      <nationality>54899</nationality>
      <universalId>0001444785</universalId>
      <companyType>خصوصي</companyType>
      <cellphoneNo>02122822705</cellphoneNo>
      <addressType>OTHER</addressType>
      <provinceCode>02</provinceCode>
      <cityName>آمستردام</cityName>
      <eparchyCode>33368</eparchyCode>
      <cid>11639</cid>
      <approveDate>1400/04/20</approveDate>
      <approveType>MANUALLY</approveType>
      <createBranchCode>1</createBranchCode>
      <createDate>1398/08/20</createDate>
      <createTime>18:05:31.962</createTime>
      <customerType>ForeignLegalCustomer</customerType>
      <cellphoneNumber>09194440616</cellphoneNumber>
      <shahab>4000000014447851</shahab>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO>
    <com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO>
      <birthCityCode>11100</birthCityCode>
      <birthCityName>نظر آباد</birthCityName>
      <birthDate>1323/06/02</birthDate>
      <customerId>101116</customerId>
      <deathStatus>ALIVE</deathStatus>
      <degreeType>PRIMARY</degreeType>
      <fatherName>لاخق</fatherName>
      <firstName>نماز</firstName>
      <genderType>MALE</genderType>
      <identificationNumber>0</identificationNumber>
      <lastName>احمدين</lastName>
      <marriageType>OTHER</marriageType>
      <nationalCode>5399896011</nationalCode>
      <birthCertificateSerialNumber>د28153535</birthCertificateSerialNumber>
      <validateCustomer>NOTSENDED</validateCustomer>
      <address>محل سکونت - زنجان - زنجان - خيابان اصلي -   پلاک پلاک</address>
      <postCode>1951943556</postCode>
      <cellphoneNo>02122822705</cellphoneNo>
      <addressType>HOME</addressType>
      <provinceCode>12</provinceCode>
      <cityName>زنجان</cityName>
      <eparchyCode>10000</eparchyCode>
      <serialNumber>153535</serialNumber>
      <seriNumber>د28</seriNumber>
      <isSecondary>false</isSecondary>
      <cid>101116</cid>
      <approveDate>1400/04/20</approveDate>
      <approveType>MANUALLY</approveType>
      <createBranchCode>202</createBranchCode>
      <createDate>1399/09/04</createDate>
      <createTime>12:48:04.673</createTime>
      <customerType>RealCustomer</customerType>
      <cellphoneNumber>09354529434</cellphoneNumber>
      <shahab></shahab>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO>
  </customerList>
  <AccountHaveSupportType>
    <name>HAVE_NOT_SUPPORT</name>
    <description>حساب پشتیبان ندارد</description>
    <code>0</code>
  </AccountHaveSupportType>
  <RightOfWithdrawalType>
    <name>NO_VALUE</name>
    <description>بدون مقدار</description>
    <code>0</code>
  </RightOfWithdrawalType>
  <trusteeBranchCode>201</trusteeBranchCode>
  <customerPortionVOList>
    <com.fanap.business.deposit.service.valueobjects.CustomerPortionVO>
      <customerNumber>11639</customerNumber>
      <portion>100</portion>
    </com.fanap.business.deposit.service.valueobjects.CustomerPortionVO>
  </customerPortionVOList>
  <isRial>true</isRial>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>oldAccountTypeNumber</string>
      <string></string>
    </entry>
  </otherValues>
  <errorMessage></errorMessage>
  <responseTimeMillis>3744</responseTimeMillis>
  <requestDateTime>1400/04/20-18:05.22.308</requestDateTime>
  <responseDateTime>1400/04/20-18:05.26.052</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.AccountVO>
";
            await MediatorGetAccountInfo.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("PersonCode : 5399896011", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task InvalidInput_generateException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	        ""LetterNumber"":""0123456789987654"", 
	        ""Organization"" :1 , 
	        ""AccountNumber"" :"""", 
	        ""PersonType"": 1, 
	        ""PersonCode"" :""10102946956"", 
	        ""IsReal"" :false}");
            await MediatorStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :3", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
