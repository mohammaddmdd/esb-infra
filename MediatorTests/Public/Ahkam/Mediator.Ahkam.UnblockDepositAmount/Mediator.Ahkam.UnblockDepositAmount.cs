using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ahkam.UnblockDepositAmount
{
    public class Mediator : MediatorInitializer<global::Mediator.Ahkam.UnblockDepositAmount.Mediator>
    {
        [Fact]
        public async Task Mediator_ExceptionIninquiryMediator_EmptyExtravalue()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""LetterNumber"":""0123456789987654"", 
	                    ""Organization"" :1 , 
	                    ""AccountNumber"" :""390570000112010000002001"", 
	                    ""PersonType"":2 , 
	                    ""PersonCode"" :""10102946956"", 
	                    ""BlockLetterNumber"" :""18772"",
	                    ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", null);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_UnsuccessInquiry_ErrorCode4() 
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""LetterNumber"":""0123456789987654"", 
	                    ""Organization"" :1 , 
	                    ""AccountNumber"" :""390570000112010000002001"", 
	                    ""PersonType"":1 , 
	                    ""PersonCode"" :""10102946956"", 
	                    ""BlockLetterNumber"" :""18772"",
	                    ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":false,""RsCode"":1128,""Message"":""شماره شبا معتبر نمی باشد.""}");
            DispatcherMessage.SetExtraValue("AhkamTransaction", @"{""Organization"":1,""LetterNumber"":""18776"",""PersonType"":1,""PersonCode"":""0430508832"",""BlockAmount"":4,""BlockedAmount"":4,""AccountNumber"":""390570000112010000002001"",""DueDate"":""1399/10/02"",""ErrorCode"":""DE_01"",""TransactionCode"":null,""TransactionId"":""1/18776/390570000112010000002001"",""IsSuccess"":true,""Message"":null,""DataKind"":0}");
            DispatcherMessage.ApiOptions.Add("BankName", "Pasargad");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :4", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidPersonCodeForPersonType_UnsuccessErrorCode6()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                            ""LetterNumber"":""0123456789987654"", 
	                            ""Organization"" :1 , 
	                            ""AccountNumber"" :""390570000112010000002001"", 
	                            ""PersonType"":1 , 
	                            ""PersonCode"" :""10102946956"", 
	                            ""BlockLetterNumber"" :""1234567890123456"",
	                            ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",
""LastChangeDate"":""1399/08/08-09:52.30.790"",
""BesAmount"":1744740587224.0,
""BedAmount"":2004484386928.0,
""BlockAmount"":2034.0,
""BlockDate"":""1399/08/08"",
""StampCount"":""0"",
""SignCount"":""0"",
""SignDescription"":""توضيحات"",
""CreateBranchCode"":""1"",
""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},
""ActualAmount"":259743801738.0,
""AvailableAmount"":259743799704.0,
""TrusteeBranchCode"":"""",
""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},
""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},
""AccountOwnershipType"":{""Code"":1,""Name"":""LEGAL"",""Description"":""حقوقی""},
""CustomerList"":[{""CustomerType"":""LegalCustomer"",
""OwnerPercent"":null,""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",
""CustomerId"":""10000002"",""PostCode"":""1254896574"",
""State"":""فعال"",""ValidateCustomer"":""NOTSENDED"",
""CellphoneNo"":""24597777"",""Email"":""bankpasargad@gmail.com"",
""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""تهران"",
""EparchyCode"":""10000"",""Cid"":""10000002"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",
""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""09193162907"",
""Shahab"":""2000010102946952"",""NameDescPe"":""بانک پاسارگاد"",
""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی"",
""NationalId"":""10102946956"",
""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254300"",
""RegisterLocation"":""تهران"",""NationalCode"":null,""FirstName"":null,
""LastName"":null,""BirthDate"":null,""DeathStatus"":null,
""DegreeType"":null,""FatherName"":null,""GenderType"":null,
""IdentificationNumber"":null,""MarriageType"":null,
""BirthCityCode"":null,""BirthCityName"":null,
""BirthCertificateSerialNumber"":null,""SerialNumber"":null,
""SeriNumber"":null},
{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,
""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",
""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,
""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""02177885656"",
""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",
""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",
""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09019108977"",
""Shahab"":""1111111111111111"",""NameDescPe"":null,
""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,
""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,
""NationalCode"":""0430508832"",""FirstName"":""شيوا"",""LastName"":""طالب زاده"",""BirthDate"":""1396/12/10"",
""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",
""FatherName"":""احمد"",""GenderType"":""FEMALE"",
""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",
""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",
""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":"""",""SeriNumber"":""ا23""}]}}");
            DispatcherMessage.SetExtraValue("AhkamTransaction", @"{""Organization"":1,""LetterNumber"":""18776"",""PersonType"":1,""PersonCode"":""0430508832"",""BlockAmount"":4,""BlockedAmount"":4,""AccountNumber"":""390570000112010000002001"",""DueDate"":""1399/10/02"",""ErrorCode"":""DE_01"",""TransactionCode"":null,""TransactionId"":""1/18776/390570000112010000002001"",""IsSuccess"":true,""Message"":null,""DataKind"":0}");
            DispatcherMessage.SetExtraValue("IsRial", true);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :6", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        //no person
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""LetterNumber"":""0123456789987654"", 
	                    ""Organization"" :1 , 
	                    ""AccountNumber"" :""390570000112010000002001"", 
	                    ""PersonType"":2 , 
	                    ""PersonCode"" :""10102946956"", 
	                    ""BlockLetterNumber"" :""18772"",
	                    ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",
""LastChangeDate"":""1399/08/08-09:52.30.790"",
""BesAmount"":1744740587224.0,
""BedAmount"":2004484386928.0,
""BlockAmount"":2034.0,
""BlockDate"":""1399/08/08"",
""StampCount"":""0"",
""SignCount"":""0"",
""SignDescription"":""توضيحات"",
""CreateBranchCode"":""1"",
""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},
""ActualAmount"":259743801738.0,
""AvailableAmount"":259743799704.0,
""TrusteeBranchCode"":"""",
""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},
""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},
""AccountOwnershipType"":{""Code"":null,""Name"":""LEGAL"",""Description"":""حقوقی""},
""CustomerList"":[{""CustomerType"":""LegalCustomer"",
""OwnerPercent"":null,""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",
""CustomerId"":""10000002"",""PostCode"":""1254896574"",
""State"":""فعال"",""ValidateCustomer"":""NOTSENDED"",
""CellphoneNo"":""24597777"",""Email"":""bankpasargad@gmail.com"",
""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""تهران"",
""EparchyCode"":""10000"",""Cid"":""10000002"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",
""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""09193162907"",
""Shahab"":""2000010102946952"",""NameDescPe"":""بانک پاسارگاد"",
""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی"",
""NationalId"":""10102946956"",
""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254300"",
""RegisterLocation"":""تهران"",""NationalCode"":null,""FirstName"":null,
""LastName"":null,""BirthDate"":null,""DeathStatus"":null,
""DegreeType"":null,""FatherName"":null,""GenderType"":null,
""IdentificationNumber"":null,""MarriageType"":null,
""BirthCityCode"":null,""BirthCityName"":null,
""BirthCertificateSerialNumber"":null,""SerialNumber"":null,
""SeriNumber"":null},
{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,
""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",
""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,
""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""02177885656"",
""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",
""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",
""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09019108977"",
""Shahab"":""1111111111111111"",""NameDescPe"":null,
""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,
""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,
""NationalCode"":""0430508832"",""FirstName"":""شيوا"",""LastName"":""طالب زاده"",""BirthDate"":""1396/12/10"",
""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",
""FatherName"":""احمد"",""GenderType"":""FEMALE"",
""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",
""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",
""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":"""",""SeriNumber"":""ا23""}]}}");
            DispatcherMessage.SetExtraValue("AhkamTransaction", @"{""Organization"":1,""LetterNumber"":""18776"",""PersonType"":1,""PersonCode"":""0430508832"",""BlockAmount"":4,""BlockedAmount"":4,""AccountNumber"":""390570000112010000002001"",""DueDate"":""1399/10/02"",""ErrorCode"":""DE_01"",""TransactionCode"":null,""TransactionId"":""1/18776/390570000112010000002001"",""IsSuccess"":true,""Message"":null,""DataKind"":0}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var unblockDepositTransaction  = new DepositStateChangesTransaction();
            DispatcherMessage.Transactions.Add(new Transaction<DepositStateChangesTransaction>("UnitTestTransactionId", DispatcherMessage.ClientId, unblockDepositTransaction, TransactionKind.UnblockDeposit));
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                  <rsCode>DE_01</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage></errorMessage>
                                  <responseTimeMillis>6568</responseTimeMillis>
                                  <requestDateTime>1399/07/07-09:47.20.147</requestDateTime>
                                  <responseDateTime>1399/07/07-09:47.26.715</responseDateTime>
                                </com.fanap.business.deposit.valueobjects.GeneralVO>"; 
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.EndPointResponse == string.Empty); 

        }
        [Fact]
        public async Task Mediator_InvalidData_unSuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""LetterNumber"":""0123456789987654"", 
	                    ""Organization"" :1 , 
	                    ""AccountNumber"" :""390570000112010000002001"", 
	                    ""PersonType"":2 , 
	                    ""PersonCode"" :""10102946956"", 
	                    ""BlockLetterNumber"" :""18772"",
	                    ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",
""LastChangeDate"":""1399/08/08-09:52.30.790"",
""BesAmount"":1744740587224.0,
""BedAmount"":2004484386928.0,
""BlockAmount"":2034.0,
""BlockDate"":""1399/08/08"",
""StampCount"":""0"",
""SignCount"":""0"",
""SignDescription"":""توضيحات"",
""CreateBranchCode"":""1"",
""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},
""ActualAmount"":259743801738.0,
""AvailableAmount"":259743799704.0,
""TrusteeBranchCode"":"""",
""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},
""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},
""AccountOwnershipType"":{""Code"":null,""Name"":""LEGAL"",""Description"":""حقوقی""},
""CustomerList"":[{""CustomerType"":""LegalCustomer"",
""OwnerPercent"":null,""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",
""CustomerId"":""10000002"",""PostCode"":""1254896574"",
""State"":""فعال"",""ValidateCustomer"":""NOTSENDED"",
""CellphoneNo"":""24597777"",""Email"":""bankpasargad@gmail.com"",
""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""تهران"",
""EparchyCode"":""10000"",""Cid"":""10000002"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",
""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""09193162907"",
""Shahab"":""2000010102946952"",""NameDescPe"":""بانک پاسارگاد"",
""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی"",
""NationalId"":""10102946956"",
""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254300"",
""RegisterLocation"":""تهران"",""NationalCode"":null,""FirstName"":null,
""LastName"":null,""BirthDate"":null,""DeathStatus"":null,
""DegreeType"":null,""FatherName"":null,""GenderType"":null,
""IdentificationNumber"":null,""MarriageType"":null,
""BirthCityCode"":null,""BirthCityName"":null,
""BirthCertificateSerialNumber"":null,""SerialNumber"":null,
""SeriNumber"":null},
{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,
""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",
""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,
""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""02177885656"",
""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",
""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",
""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09019108977"",
""Shahab"":""1111111111111111"",""NameDescPe"":null,
""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,
""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,
""NationalCode"":""0430508832"",""FirstName"":""شيوا"",""LastName"":""طالب زاده"",""BirthDate"":""1396/12/10"",
""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",
""FatherName"":""احمد"",""GenderType"":""FEMALE"",
""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",
""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",
""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":"""",""SeriNumber"":""ا23""}]}}");
            DispatcherMessage.SetExtraValue("AhkamTransaction", @"{""Organization"":1,""LetterNumber"":""18776"",""PersonType"":1,""PersonCode"":""0430508832"",""BlockAmount"":4,""BlockedAmount"":4,""AccountNumber"":""390570000112010000002001"",""DueDate"":""1399/10/02"",""ErrorCode"":""DE_01"",""TransactionCode"":null,""TransactionId"":""1/18776/390570000112010000002001"",""IsSuccess"":true,""Message"":null,""DataKind"":0}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var unblockDepositTransaction = new DepositStateChangesTransaction();
            DispatcherMessage.Transactions.Add(new Transaction<DepositStateChangesTransaction>("UnitTestTransactionId", DispatcherMessage.ClientId, unblockDepositTransaction, TransactionKind.UnblockDeposit));

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                      <rsCode>DE_05</rsCode>
                                      <transactionCode>-1</transactionCode>
                                      <otherValues/>
                                      <errorMessage>مبلغ رفع انسداد جهت رفع انسداد موجودی را وارد کنید.</errorMessage>
                                      <responseTimeMillis>2090</responseTimeMillis>
                                      <requestDateTime>1399/08/08-11:50.41.522</requestDateTime>
                                      <responseDateTime>1399/08/08-11:50.43.612</responseDateTime>
                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :8", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }
        [Fact]
        public async Task Mediator_PersonCodeNotInCustomerList()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""LetterNumber"":""0123456789987654"", 
	                    ""Organization"" :1 , 
	                    ""AccountNumber"" :""390570000112010000002001"", 
	                    ""PersonType"":2 , 
	                    ""PersonCode"" :""10102946956"", 
	                    ""BlockLetterNumber"" :""18772"",
	                    ""IsReal"" :true}");
            DispatcherMessage.SetExtraValue("AccountInfoResponse", @"{""IsSuccess"":true,""RsCode"":1,""Message"":""عمليات با موفقيت انجام شد"",""ResultData"":{""AccountNum"":""1.120.10000002.1"",""Iban"":""IR390570000112010000002001"",""CreateDate"":""1397/08/27"",
""LastChangeDate"":""1399/08/08-09:52.30.790"",
""BesAmount"":1744740587224.0,
""BedAmount"":2004484386928.0,
""BlockAmount"":2034.0,
""BlockDate"":""1399/08/08"",
""StampCount"":""0"",
""SignCount"":""0"",
""SignDescription"":""توضيحات"",
""CreateBranchCode"":""1"",
""RightOfWithdrawalType"":{""Code"":0,""Name"":""NO_VALUE"",""Description"":""بدون مقدار""},
""ActualAmount"":259743801738.0,
""AvailableAmount"":259743799704.0,
""TrusteeBranchCode"":"""",
""AccountType"":{""Code"":8745,""Description"":""سپرده قرض الحسنه جاري نزد بانک مرکزي - ساتنا""},
""AccountStatus"":{""Code"":0,""Name"":""NORMAL"",""Description"":""فعال""},
""AccountOwnershipType"":{""Code"":null,""Name"":""LEGAL"",""Description"":""حقوقی""},
""CustomerList"":[{""CustomerType"":""LegalCustomer"",
""OwnerPercent"":null,""Address"":""آدرس - تهران - تهران - ميرداماد -   پلاک 12 -   طبقه 15 -   واحد 58"",
""CustomerId"":""10000002"",""PostCode"":""1254896574"",
""State"":""فعال"",""ValidateCustomer"":""NOTSENDED"",
""CellphoneNo"":""24597777"",""Email"":""bankpasargad@gmail.com"",
""AddressType"":""WORK"",""ProvinceCode"":""08"",""CityName"":""تهران"",
""EparchyCode"":""10000"",""Cid"":""10000002"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1399/01/25"",
""CreateTime"":""01:20:41.760"",""CellphoneNumber"":""09193162907"",
""Shahab"":""2000010102946952"",""NameDescPe"":""بانک پاسارگاد"",
""CompanyActivity"":""خيريه دهنده"",""CompanyType"":""aaaaaaخاصaaaaaaaaaaسهامی"",
""NationalId"":""10102946958"",
""RegisterDate"":""1384/06/13"",""RegisterNumber"":""254300"",
""RegisterLocation"":""تهران"",""NationalCode"":null,""FirstName"":null,
""LastName"":null,""BirthDate"":null,""DeathStatus"":null,
""DegreeType"":null,""FatherName"":null,""GenderType"":null,
""IdentificationNumber"":null,""MarriageType"":null,
""BirthCityCode"":null,""BirthCityName"":null,
""BirthCertificateSerialNumber"":null,""SerialNumber"":null,
""SeriNumber"":null},
{""CustomerType"":""RealCustomer"",""OwnerPercent"":null,
""Address"":""محل سکونت - تهران - تهران - تهران - عباسي -   پلاک 1111"",
""CustomerId"":""100"",""PostCode"":""1111111111"",""State"":null,
""ValidateCustomer"":""NOTSENDED"",""CellphoneNo"":""02177885656"",
""Email"":null,""AddressType"":""HOME"",""ProvinceCode"":""08"",
""CityName"":""تهران"",""EparchyCode"":""10000"",""Cid"":""100"",
""ApproveDate"":""1399/08/10"",""ApproveType"":""MANUALLY"",
""CreateBranchCode"":""1"",""CreateDate"":""1397/08/26"",
""CreateTime"":""14:33:58.308"",""CellphoneNumber"":""09019108977"",
""Shahab"":""1111111111111111"",""NameDescPe"":null,
""CompanyActivity"":null,""CompanyType"":null,""NationalId"":null,
""RegisterDate"":null,""RegisterNumber"":null,""RegisterLocation"":null,
""NationalCode"":""0430508832"",""FirstName"":""شيوا"",""LastName"":""طالب زاده"",""BirthDate"":""1396/12/10"",
""DeathStatus"":""ALIVE"",""DegreeType"":""MA"",
""FatherName"":""احمد"",""GenderType"":""FEMALE"",
""IdentificationNumber"":""22222"",""MarriageType"":""MARRIED"",
""BirthCityCode"":""94000"",""BirthCityName"":""بابل"",
""BirthCertificateSerialNumber"":""ا23326598"",""SerialNumber"":"""",""SeriNumber"":""ا23""}]}}");
            DispatcherMessage.SetExtraValue("AhkamTransaction", @"{""Organization"":1,""LetterNumber"":""18776"",""PersonType"":1,""PersonCode"":""0430508832"",""BlockAmount"":4,""BlockedAmount"":4,""AccountNumber"":""390570000112010000002001"",""DueDate"":""1399/10/02"",""ErrorCode"":""DE_01"",""TransactionCode"":null,""TransactionId"":""1/18776/390570000112010000002001"",""IsSuccess"":true,""Message"":null,""DataKind"":0}");
            DispatcherMessage.SetExtraValue("IsRial", true);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("ErrorCode :19", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
    }
}
