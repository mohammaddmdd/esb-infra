using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.SSO.SignInWithSign.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.RequestModelBuilder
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
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                CallbackUri = RandomGenerator.StringMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
                ClientId = RandomGenerator.StringMaker.Get(),
                CodeChallenge = RandomGenerator.StringMaker.Get(),
                CodeChallengeMethod = RandomGenerator.StringMaker.Get(),
                DisContinueUrl = RandomGenerator.StringMaker.Get(),
                Identity = RandomGenerator.StringMaker.GetNumeric(11),
                IdentityType = RandomGenerator.StringMaker.Get(),
                LinkDeliveryType = RandomGenerator.StringMaker.Get(),
                RedirectUri = RandomGenerator.StringMaker.Get(),
                Referrer = RandomGenerator.StringMaker.Get(),
                ReferrerType = RandomGenerator.StringMaker.Get(),
                ResetPasswordUrl = RandomGenerator.StringMaker.Get(),
                ResponseType = RandomGenerator.StringMaker.Get(),
                State = RandomGenerator.StringMaker.Get(),
                KeyId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}