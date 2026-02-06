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
        public static InputRequestEx ValidModel { get; }
        public static InputRequestDgtPure ValidDgtPureModel { get; }
        public static InputRequestDgtInPure ValidDgtInPureModel { get; }


        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidDgtPureModel = BuildDgtPureValidModel();
            ValidDgtInPureModel = BuildDgtInPureValidModel();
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

        public static TheoryData<InputTest> SuccessModelDgtPure
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidDgtPureModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessModelDgtInPure
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidDgtInPureModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestEx BuildValidModel()
        {
            return new InputRequestEx()
            {
                DeviceUid = RandomGenerator.StringMaker.Get(5),
                DeviceName = RandomGenerator.StringMaker.Get(5),
                ReNew = false,
                KeyFormat = RandomGenerator.StringMaker.Get(3),
                DeviceOs = RandomGenerator.StringMaker.Get(5),
                DeviceAppVersion = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceOsVersion = RandomGenerator.StringMaker.GetNumeric(10),
                ReleaseVersion = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceType = RandomGenerator.StringMaker.GetNumeric(10),
                Pvkey = RandomGenerator.StringMaker.GetNumeric(10)
            };
        }
        private static InputRequestDgtPure BuildDgtPureValidModel()
        {
            return new InputRequestDgtPure()
            {
                ClientId = RandomGenerator.StringMaker.Get(10),
                DeviceUid = RandomGenerator.StringMaker.Get(5),
                DeviceName = RandomGenerator.StringMaker.Get(5),
                DeviceOs = RandomGenerator.StringMaker.Get(5),
                DeviceAppVersion = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceOsVersion = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceType = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceAppName = RandomGenerator.StringMaker.Get(5),
                Algorithm = RandomGenerator.StringMaker.Get(5),
                DeviceClientIp = RandomGenerator.StringMaker.Get(5),
                DeviceLat = RandomGenerator.StringMaker.Get(5),
                DeviceLon = RandomGenerator.StringMaker.Get(5)
            };
        }

        private static InputRequestDgtInPure BuildDgtInPureValidModel()
        {
            return new InputRequestDgtInPure()
            {
                ClientId = RandomGenerator.StringMaker.Get(10),
                DeviceUid = RandomGenerator.StringMaker.Get(5),
                DeviceName = RandomGenerator.StringMaker.Get(5),
                DeviceOs = RandomGenerator.StringMaker.Get(5),
                DeviceAppVersion = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceOsVersion = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceType = RandomGenerator.StringMaker.GetNumeric(10),
                DeviceAppName = RandomGenerator.StringMaker.Get(5),
                Algorithm = RandomGenerator.StringMaker.Get(5),
                DeviceClientIp = RandomGenerator.StringMaker.Get(5),
                DeviceLat = RandomGenerator.StringMaker.Get(5),
                DeviceLon = RandomGenerator.StringMaker.Get(5),
                ResponseType = RandomGenerator.StringMaker.Get(10),
                Scope = RandomGenerator.StringMaker.Get(10),
                Identity = RandomGenerator.StringMaker.Get(10),
                IdentityType = RandomGenerator.StringMaker.Get(10),
                CodeChallenge = RandomGenerator.StringMaker.Get(10),
                CodeChallengeMethod = RandomGenerator.StringMaker.Get(10),
                Referrer = RandomGenerator.StringMaker.Get(10),
                ReferrerType = RandomGenerator.StringMaker.Get(10),
                LinkDeliveryType = RandomGenerator.StringMaker.Get(10),
                DisCounntUrl = RandomGenerator.StringMaker.Get(10),
                RestPasswordUrl = RandomGenerator.StringMaker.Get(10)
            };
        }
    }
}
