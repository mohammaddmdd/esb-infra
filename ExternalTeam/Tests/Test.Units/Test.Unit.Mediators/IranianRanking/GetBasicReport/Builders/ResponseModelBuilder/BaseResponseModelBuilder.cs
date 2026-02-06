using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Models;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels;
using System.Collections.Generic;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponseLegalPerson { get; }
        public static ResponseTest SuccessResponseRealPerson { get; }

        public static ResponseTest UnsuccessResponse { get; }
        public static ResponseTest UnsuccessListResponse { get; }
        public static ResponseTest UnsuccessEmptyErrorResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponseLegalPerson = SuccessResultLegalPerson();
            SuccessResponseRealPerson = SuccessResultRealPerson();
            UnsuccessResponse = FailedBuilder();
            UnsuccessListResponse = FailedListBuilder();
            UnsuccessEmptyErrorResponse = FailedEmptyErrorBuilder();
        }

        private static ResponseTest FailedEmptyErrorBuilder()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.IntegerMaker.Get(),
                Status = RandomGenerator.IntegerMaker.Get(300, 500),
                MessageList = null
            };
        }

        private static ResponseTest FailedBuilder()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.IntegerMaker.Get(),
                Status = RandomGenerator.IntegerMaker.Get(300, 500),
                MessageList = RandomGenerator.ListMaker.GetString(1)
            };
        }

        private static ResponseTest FailedListBuilder()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.IntegerMaker.Get(),
                Status = RandomGenerator.IntegerMaker.Get(300, 500),
                MessageList = RandomGenerator.ListMaker.GetString(3),
            };
        }



        public static TheoryData<InputTest> SuccessModelRealPerson
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },SuccessResponseRealPerson.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> SuccessModelLegalPerson
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },SuccessResponseLegalPerson.ToJson())
                };

                return theoryData;
            }
        }


        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessListModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessListResponse.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnsuccessEmptyErrorModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessEmptyErrorResponse.ToJson())
                };

                return theoryData;
            }
        }

        #region PRIVATE METHODS

        private static ResponseTest SuccessResultLegalPerson()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.IntegerMaker.Get(),
                Status = RandomGenerator.IntegerMaker.Get(200, 202),
                Data = new BaseInquiryResponseTest
                {
                    InquiryCreatedDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    InquiryStats = GetInquiryStatsList(),
                    PersonInformation = new PersonInformationResponseTest()
                    {
                        Name = Faker.Name.First(),
                        NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                        Address = Faker.Address.StreetAddress(),
                        HasBlockedContract = RandomGenerator.BoolMaker.Get(),
                        Contacts = new List<ContactResponseTest>() { new ContactResponseTest() { Title = RandomGenerator.StringMaker.Get(), Value = RandomGenerator.StringMaker.Get() } },
                        CompanyType = Faker.Company.Name(),
                        RegistrationNumber = RandomGenerator.StringMaker.GetNumeric(15)
                    },
                    PersonRoles = GetPersonRoles(),
                    ReportUniqueId = RandomGenerator.StringMaker.GetGuid(),
                    SummaryInformationRelatedToContracts = GetContacts(),
                    SummaryInformationRelatedToContractsSum = GetSum()

                }
            };
        }
        private static ResponseTest SuccessResultRealPerson()
        {
            return new ResponseTest()
            {
                Total = RandomGenerator.IntegerMaker.Get(),
                Status = RandomGenerator.IntegerMaker.Get(200, 202),
                Data = new BaseInquiryResponseTest
                {

                    InquiryCreatedDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    InquiryStats = GetInquiryStatsList(),
                    PersonInformation = new PersonInformationResponseTest()
                    {
                        Address = Faker.Address.StreetAddress(),
                        Contacts = new List<ContactResponseTest>() { new ContactResponseTest() { Title = RandomGenerator.StringMaker.Get(), Value = RandomGenerator.StringMaker.Get() } },
                        DateOfBirth = RandomGenerator.StringMaker.GetTimeNow(),
                        Family = Faker.Name.Last(),
                        FatherName = Faker.Name.First(),
                        HasBlockedContract = RandomGenerator.BoolMaker.Get(),
                        MaritalStatus = RandomGenerator.StringMaker.Get(),
                        Name = Faker.Name.First(),
                        NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                        PlaceOfBirth = Faker.Address.City(),
                        Sex = RandomGenerator.BoolMaker.Get().ToString(),

                    },
                    PersonRoles = GetPersonRoles(),
                    ReportUniqueId = RandomGenerator.StringMaker.GetGuid(),
                    SummaryInformationRelatedToContracts = GetContacts(),
                    SummaryInformationRelatedToContractsSum = GetSum()

                }
            };
        }

        private static List<SummaryInformationRelatedToContractsSumResponseTest> GetSum()
        {
            var sum = new List<SummaryInformationRelatedToContractsSumResponseTest>();
            for (int i = 0; i < 4; i++)
            {
                sum.Add(
                    new SummaryInformationRelatedToContractsSumResponseTest()
                    {
                        Currency = Faker.Currency.Name(),
                        InProgressContractsCount = RandomGenerator.LongMaker.Get(),
                        OutstandingAmount = RandomGenerator.DecimalMaker.Get(),
                        OverdueAmount = RandomGenerator.DecimalMaker.Get(),
                        TerminatedContractsCount = RandomGenerator.LongMaker.Get(),
                    });
            }

            return sum;
        }

        private static List<SummaryInformationRelatedToContractResponseTest> GetContacts()
        {
            var contacts = new List<SummaryInformationRelatedToContractResponseTest>();
            for (int i = 0; i < 4; i++)
            {
                contacts.Add(
                    new SummaryInformationRelatedToContractResponseTest()
                    {
                        Currency = Faker.Currency.Name(),
                        InProgressContractsCount = RandomGenerator.LongMaker.Get(),
                        OrganizationName = Faker.Company.Name(),
                        OutstandingAmount = RandomGenerator.DecimalMaker.Get(),
                        OverdueAmount = RandomGenerator.DecimalMaker.Get(),
                        TerminatedContractsCount = RandomGenerator.LongMaker.Get(),
                        TypeOfFinancing = RandomGenerator.StringMaker.Get(7),
                    });
            }

            return contacts;
        }

        private static List<PersonRoleResponseTest> GetPersonRoles()
        {
            var roles = new List<PersonRoleResponseTest>();
            for (int i = 0; i < 4; i++)
            {
                roles.Add(
                    new PersonRoleResponseTest()
                    {
                        NumberOfContracts = RandomGenerator.LongMaker.Get(),
                        Title = RandomGenerator.StringMaker.Get(),
                    });
            }

            return roles;
        }

        private static List<InquiryStatsResponseTest> GetInquiryStatsList()
        {
            var inquiry = new List<InquiryStatsResponseTest>();
            for (int i = 0; i < 4; i++)
            {
                inquiry.Add(
                    new InquiryStatsResponseTest()
                    {
                        ContractNegativeStatusCount = RandomGenerator.LongMaker.Get(),
                        LastMonthInquiryCount = RandomGenerator.LongMaker.Get(),
                        LastYearInquiryCount = RandomGenerator.LongMaker.Get(),
                        OrganizationType = RandomGenerator.StringMaker.Get(4),
                        PersonNegativeStatusCount = RandomGenerator.LongMaker.Get(),
                    });
            }

            return inquiry;
        }
        #endregion

    }
}
