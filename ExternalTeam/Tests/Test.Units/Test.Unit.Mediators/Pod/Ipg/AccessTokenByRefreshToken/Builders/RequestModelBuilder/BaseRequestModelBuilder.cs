using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models;

namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                RefreshToken = RandomGenerator.StringMaker.Get(),
                RedirectUri = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
