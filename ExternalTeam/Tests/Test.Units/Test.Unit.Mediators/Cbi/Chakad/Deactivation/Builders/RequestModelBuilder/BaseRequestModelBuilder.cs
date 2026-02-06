using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models.SubModels;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        protected static InputRequestTest ValidModel { get; }
        protected static InputRequestTest NullOrganizationValidModel { get; }
        protected static InputRequestTest EmptyOrganizationValidModel { get; }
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

        public static TheoryData<InputTest> NullOrganizationSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, NullOrganizationValidModel.ToJson()),
                };

                return theoryData;
            }
        }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            NullOrganizationValidModel = BuildNullOrganizationValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                TokenType = RandomGenerator.IntegerMaker.Get(1,9),
                BankCode = RandomGenerator.StringMaker.GetNumeric(2),
                LegalStamp = RandomGenerator.IntegerMaker.Get(0, 9),
                RequestDateTime = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                Customer = BuildCustomer(),
                Organization = BuildOrganization(),
            };
        }
        private static InputRequestTest BuildNullOrganizationValidModel() {
            var model = BuildValidModel();
            model.Organization = null;
            return model;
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
    }
}
