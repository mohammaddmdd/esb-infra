using Test.Unit.Shared.Providers;
using Test.Unit.Mediators.Sso.Models;
using Test.Unit.Shared.Generators;
using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Sso.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder : SsoProvider<ResponseTest>
    {
        public BaseResponseModelBuilder() : base() { }

        public static ResponseTest SuccessTestModel { get; }
        public static ResponseTest UnsuccessTestInvalidModel { get; }

        static BaseResponseModelBuilder()
        {
            BuildNullPerProeprties();
            SuccessTestModel = BuildSuccessModel();
            UnsuccessTestInvalidModel = BuildInvalidModel();
        }

        public static TheoryData<InputTest> SuccessNullPerPropertyModel
        {
            get
            {
                return SuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.SuccessResult);
            }
        }

        public static TheoryData<InputTest> UnsuccessNullPerPropertyModel
        {
            get
            {
                return UnsuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.UnknownError);
            }
        }

        public static TheoryData<InputTest> NullPerPropertyModel
        {
            get
            {
                return NullPerPropertyResponseModels.SetInputTest();
            }
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest
            {
                RsCode = 4000,
                Guid = RandomGenerator.StringMaker.Get(),
                RequestId = RandomGenerator.StringMaker.Get(),
                SignedData = RandomGenerator.StringMaker.Get(),
                ErrorMessage = null
            };
        }

        private static ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {
                RsCode = 1000,
                Guid = RandomGenerator.StringMaker.Get(),
                RequestId = RandomGenerator.StringMaker.Get(),
                SignedData = RandomGenerator.StringMaker.Get(),
                ErrorMessage = new Models.SubModels.ErrorMessageTest
                { 
                    Message = "خطای داخلی",
                    Time = RandomGenerator.StringMaker.Get()
                }
            };
        }
    }
}
