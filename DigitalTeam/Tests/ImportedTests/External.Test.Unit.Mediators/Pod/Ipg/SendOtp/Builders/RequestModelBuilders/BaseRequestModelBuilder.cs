using Xunit;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.SendOtp.Models;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.SendOtp.Shared;

namespace Test.Unit.Mediators.Pod.Ipg.SendOtp.Builders.RequestModelBuilders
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
                CellphoneNumber = Faker.Phone.Number().ToString(),
                KeyId = RandomGenerator.StringMaker.Get(),
                IdentityType=RandomGenerator.StringMaker.Get(),
                ResponseType=Faker.Enum.Random<ResponseTypes>().ToString(),
                Scope = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
