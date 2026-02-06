using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Models;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Models.SubModels;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.Activation.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        protected static InputRequestTest ValidModel { get; }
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

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                ActivationTicketId = RandomGenerator.StringMaker.GetNumeric(16),
                TokenType = RandomGenerator.IntegerMaker.Get(),
                BankCode = RandomGenerator.StringMaker.GetNumeric(2),
                MobileNumber = RandomGenerator.StringMaker.GetNumeric(14),
                LegalStamp = RandomGenerator.IntegerMaker.Get(0, 9),
                SimlessIdentifier = RandomGenerator.StringMaker.Get(),
                ChallengeCode = RandomGenerator.StringMaker.GetNumeric(6),
                RequestDateTime = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                Customer = BuildCustomer(),
                Organization = BuildOrganization(),
                Sign = BuildSign(),
                RequestType = RandomGenerator.IntegerMaker.Get()
            };
        }
        private static CustomerInputRequestTest BuildCustomer()
        {
            return new CustomerInputRequestTest
            {
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(),
                ShahabId = RandomGenerator.StringMaker.Get(16)
            };
        }
        private static OrganizationInputRequestTest BuildOrganization()
        {
            return new OrganizationInputRequestTest
            {
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(),
                ShahabId = RandomGenerator.StringMaker.Get(16)
            };
        }
        private static SignInputRequestTest BuildSign()
        {
            return new SignInputRequestTest
            {
                Cms = RandomGenerator.StringMaker.Get(),
                LegalStamp = RandomGenerator.IntegerMaker.Get(0,9),
                SignDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                SignerOrganizationShahabId = RandomGenerator.StringMaker.Get(16),
                SignerShahabId = RandomGenerator.StringMaker.Get(16),
                SigningStatus = RandomGenerator.IntegerMaker.Get(),
                TokenType = RandomGenerator.IntegerMaker.Get()
            };
        }
    }
}
