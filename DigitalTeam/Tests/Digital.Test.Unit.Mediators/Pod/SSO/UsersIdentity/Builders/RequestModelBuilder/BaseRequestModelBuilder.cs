using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Ex.Pod.UsersIdentity.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.UsersIdentity.Builders.RequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                IdentityType = RandomGenerator.StringMaker.Get(),
                IdentityValue = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
