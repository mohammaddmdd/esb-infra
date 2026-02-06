using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        public InputRequest CacheValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public BaseRequestModelBuilder()
        {

            CacheValidModel = BuildValidModelNonCache();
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
        private InputRequest BuildValidModelNonCache()
        {
            return new InputRequest()
            {
                Info = RandomGenerator.StringMaker.Get(),
                Parameter = RandomGenerator.LongMaker.Get().ToSafeString(),
                SecondParameter = RandomGenerator.StringMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
            };
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Info = RandomGenerator.StringMaker.Get(),
                Parameter = RandomGenerator.LongMaker.Get().ToSafeString(),
                SecondParameter = RandomGenerator.StringMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}