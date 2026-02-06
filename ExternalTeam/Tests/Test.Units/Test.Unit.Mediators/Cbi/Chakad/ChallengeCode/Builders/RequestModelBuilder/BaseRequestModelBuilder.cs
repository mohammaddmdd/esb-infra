using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models.SubTestModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                TokenType=RandomGenerator.IntegerMaker.Get(),
                RequestType = RandomGenerator.IntegerMaker.Get(),
                Customer = CustomersBuilder(),
                Organization = OrganizationBuilder(),
                LegalStamp = RandomGenerator.IntegerMaker.Get(0,9),
                BankCode = RandomGenerator.StringMaker.GetNumeric(2),
                MobileNumber = RandomGenerator.StringMaker.GetNumeric(14),
                SimlessIdentifier=RandomGenerator.StringMaker.Get(50),
                RequestDateTime=RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss")
            };
        }

        private static CustomerTestInput CustomersBuilder()
        {
            return new CustomerTestInput()
            {
                ShahabId = RandomGenerator.StringMaker.GetNumeric(16),
                IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                IdType = RandomGenerator.IntegerMaker.Get(1, 4)
            };
        }

        private static OrganizationTestInput OrganizationBuilder()
        {
            return new OrganizationTestInput()
            {
                ShahabId = RandomGenerator.StringMaker.GetNumeric(16),
                IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                IdType = RandomGenerator.IntegerMaker.Get(1, 4)
            };
        }
    }
}
