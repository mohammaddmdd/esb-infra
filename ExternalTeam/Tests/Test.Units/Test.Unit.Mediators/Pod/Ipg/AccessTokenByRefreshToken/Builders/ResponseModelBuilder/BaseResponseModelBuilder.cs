using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models;

namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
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

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                AccessToken = RandomGenerator.StringMaker.Get(),
                ExpiresIn = RandomGenerator.IntegerMaker.Get(100, 120),
                DeviceUid = RandomGenerator.StringMaker.Get(),
                IdToken = RandomGenerator.StringMaker.Get(),
                RefreshToken = RandomGenerator.StringMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
                TokenType = RandomGenerator.StringMaker.Get(),
                Error = string.Empty,
                ErrorDescription = string.Empty,
            };
        }
    }
}