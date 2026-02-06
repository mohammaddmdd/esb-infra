using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.AcceptOtp.Models;

namespace Test.Unit.Mediators.Pod.Ipg.AcceptOtp.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidSuccessCodeModel { get; }
        public static Response ValidSuccessTokenModel { get; }
        public static Response ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidSuccessCodeModel = BuildSuccessCodeModel();
            ValidSuccessTokenModel = BuildSuccessTokenModel();
        }

        public static TheoryData<InputTest> SuccessCodeModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidSuccessCodeModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessTokenModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidSuccessTokenModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessCodeModel()
        {
            return new Response()
            {
                Code = RandomGenerator.StringMaker.Get(),
                DeviceUid = RandomGenerator.StringMaker.Get(),
                Error = string.Empty,
                ErrorDescription = string.Empty,
            };
        }

        private static Response BuildSuccessTokenModel()
        {
            return new Response()
            {
                AccessToken = RandomGenerator.StringMaker.Get(),
                ExpiresIn = RandomGenerator.LongMaker.Get(),
                DeviceUid = RandomGenerator.StringMaker.Get(),
                IdToken = RandomGenerator.StringMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
                TokenType = RandomGenerator.StringMaker.Get(),
                Error = string.Empty,
                ErrorDescription = string.Empty,
            };
        }
    }
}