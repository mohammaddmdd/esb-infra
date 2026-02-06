using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.SSO.DigitalSignatureRequest.Models;

namespace Test.Unit.Mediators.SSO.DigitalSignatureRequest.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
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
        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                RequestId = RandomGenerator.StringMaker.Get(),
                Owner = RandomGenerator.StringMaker.Get(),
                Holder = RandomGenerator.StringMaker.Get(),
                CertificateProfileTypeId = RandomGenerator.StringMaker.Get(),
                CertificateAlias = RandomGenerator.StringMaker.Get(),
                DataToBeSigned = RandomGenerator.StringMaker.Get(),
                DataToBeDisplayed = RandomGenerator.StringMaker.Get(),
                CallbackUrl = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
