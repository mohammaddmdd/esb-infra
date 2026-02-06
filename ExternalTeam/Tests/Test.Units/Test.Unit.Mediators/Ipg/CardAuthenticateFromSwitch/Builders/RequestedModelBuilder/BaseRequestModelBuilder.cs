using Mediator.Ipg.CardAuthenticateFromSwitch;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ipg.CardAuthenticateFromSwitch.Models;

namespace Test.Unit.Mediators.Ipg.CardAuthenticateFromSwitch.Builders.RequestedModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                CardNumber = ValidTestData.CardNumber,
                Pin2 = RandomGenerator.StringMaker.GetNumeric(6),
                Cvv2 = RandomGenerator.StringMaker.GetNumeric(3),
                ExpireMonth = 11,
                ExpireYear = 0,
                Email = ValidTestData.Email,
                ClientIP = RandomGenerator.StringMaker.Get(),
                Terminal = ModernTerminal.Internet,
                AppName = "",
                CardHolderMobileNo = ValidTestData.MobileNumber
            };
        }
    }
}
