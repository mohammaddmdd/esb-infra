using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayad.InsertChequeBookRequest
{

    public class FlowTest : MediatorInitializer<Mediator.Sayad.InsertChequeBookRequest.Mediator>
    {
        private const string invalidBankCode = @"{
            ""RequestCode"":""1013-12345fe"",
            ""BankCode"":""1277"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":"""",
                         ""Identifier"":""NationalCode"",
                         ""IdNum"":0012967845,
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";
        private const string ValidData = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";
        private const string InvalidSheeCount = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":21,
            ""PrinteryStatus"":2,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";
        private const string InvalidPrintStat = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":21,
            ""PrinteryStatus"":2,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";
        private const string InvalidMediaType = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""XXD"",
            ""AccountNumber"":""1.101001008.43""}";
        private const string InvalidIdentifierType = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""FidaCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";
        private const string InvalidGenderType = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Baby"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";
        private const string InvalidAccountRoleType = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345"",
                         ""AccountRoleTypeCode"":65,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";

        private const string InvalidShahabId = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":""123456789012345555"",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";

        private const string EmptyShahabId = @"{
            ""RequestCode"":""1013-123456"",
            ""BankCode"":""57"",
            ""BranchCode"":""457554"",
            ""BranchName"":""میدان ولیعصر"",
            ""OwnerBranchName"":""تستی"",
            ""OwnerBranchCode"":""45875"",
            ""AccountHolderDTO"":[
                        {""FirstName"":""محسن"",
                         ""LastName"":""حاتمی کیا"",
                         ""Name"":"""",
                         ""PartyType"":0,
                         ""IdentifierType"":""NationalCode"",
                         ""Identifier"":""0064512345"",
                         ""IdNum"":""12"",
                         ""BirthDate"":13991112,
                         ""CityCode"":""425"",
                         ""CityName"":""تهران"",
                         ""ShahabId"":"""",
                         ""AccountRoleTypeCode"":1,
                         ""GenderType"":""Male"",
                         ""ShareOfAccount"":100,
                         ""FatherName"":""محمد"",
                         ""IssueSerial"":""87958"",
                         ""IssueSeries"":""1-26"",
                         ""PostCode"":""1115968579""
                        }],
            ""IBAN"":""IR123456789012345678901234"",
            ""SheetCount"":25,
            ""PrinteryStatus"":0,
            ""MediaType"":""CHD"",
            ""AccountNumber"":""1.101001008.43""}";

        public static IEnumerable<object[]> InvalidData = new List<object[]>(){
           new object[]{invalidBankCode},
           new object[]{InvalidSheeCount},
           new object[]{InvalidPrintStat},
           new object[]{InvalidMediaType},
           new object[]{InvalidIdentifierType},
           new object[]{InvalidGenderType},
           new object[]{InvalidAccountRoleType},
           new object[]{InvalidShahabId},
           new object[]{EmptyShahabId},
           new object[]{ValidData},
        };

        [Theory]
        [MemberData(nameof(InvalidData))]
        public async Task Mediator_invalidBankCode_ThrowException(string requestModel)
        {
            DispatcherMessage.Client.OrganizationCodes = new List<string>() { "1013" };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestModel);
            await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                    var response = DispatcherMessage.EndPointResponse;

                });
        }
    }
}
