using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.SignInWithSign.HandShakeOrder.Builders.RequestModelBuilders
{
    internal abstract class BaseRequestModelBuilder
    {
        internal static InputRequest ValidModel { get; }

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
                Algorithm = RandomGenerator.StringMaker.Get(),
                CallbackUri = RandomGenerator.StringMaker.Get(),
                CodeChallenge = RandomGenerator.StringMaker.Get(),
                CodeChallengeMethod = RandomGenerator.StringMaker.Get(),
                DeviceAppName = RandomGenerator.StringMaker.Get(),
                DeviceAppVersion = RandomGenerator.StringMaker.Get(),
                DeviceClientIp = RandomGenerator.StringMaker.Get(),
                DeviceLat = RandomGenerator.StringMaker.Get(),
                DeviceLon = RandomGenerator.StringMaker.Get(),
                DeviceName = RandomGenerator.StringMaker.Get(),
                DeviceOs = RandomGenerator.StringMaker.Get(),
                DeviceOsVersion = RandomGenerator.StringMaker.Get(),
                DeviceType = RandomGenerator.StringMaker.Get(),
                DisContinueUrl = RandomGenerator.StringMaker.Get(),
                Identity = RandomGenerator.StringMaker.Get(),
                IdentityType = RandomGenerator.StringMaker.Get(),
                LinkDeliveryType = RandomGenerator.StringMaker.Get(),
                RedirectUri = RandomGenerator.StringMaker.Get(),
                Referrer = RandomGenerator.StringMaker.Get(),
                ReferrerType = RandomGenerator.StringMaker.Get(),
                ResetPasswordUrl = RandomGenerator.StringMaker.Get(),
                ResponseType = RandomGenerator.StringMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
                State = RandomGenerator.StringMaker.Get()
            };
        }
    }
}