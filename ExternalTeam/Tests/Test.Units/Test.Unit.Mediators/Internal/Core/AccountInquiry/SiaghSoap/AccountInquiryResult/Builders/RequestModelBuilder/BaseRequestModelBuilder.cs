using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryResult.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryResult.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InternalResponseTest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InternalResponseTest BuildValidModel()
        {
            return new InternalResponseTest()
            {
                AccountStatus = RandomGenerator.IntegerMaker.Get(0, 1),
                AvailableBalance = RandomGenerator.IntegerMaker.Get(100000, 999999),
                Persons = new List<InternalPersonTest>
                {
                    new InternalPersonTest
                    {
                        FirstName =Faker.Name.First(),
                        LastName =Faker.Name.Last(),
                        OwnerPercent = RandomGenerator.IntegerMaker.Get(),
                        PersonCode = RandomGenerator.StringMaker.GetNumeric(7),
                        PersonType =RandomGenerator.IntegerMaker.Get(1,4)
                    }
                },
                TotalBalance = RandomGenerator.IntegerMaker.Get(100000, 999999),
            };
        }
    }
}
