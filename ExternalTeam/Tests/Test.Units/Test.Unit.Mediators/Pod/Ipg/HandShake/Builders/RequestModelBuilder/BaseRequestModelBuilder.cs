using Mediator.Ex.PodIpg.HandShake.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.RequestModelBuilder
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
                DeviceUid = RandomGenerator.StringMaker.Get(),
                DeviceName = RandomGenerator.StringMaker.Get(),
                DeviceOs = RandomGenerator.StringMaker.Get(),
                DeviceAppVersion = RandomGenerator.StringMaker.Get(),
                DeviceOsVersion = RandomGenerator.StringMaker.Get(),
                DeviceType = RandomGenerator.StringMaker.Get(),
                Algorithm = RandomGenerator.StringMaker.Get(),
                DeviceAppName = RandomGenerator.StringMaker.Get(),
                DeviceClientIp = RandomGenerator.StringMaker.Get(),
                DeviceLat = RandomGenerator.StringMaker.Get(),
                DeviceLon = RandomGenerator.StringMaker.Get(),
                ClientId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}