using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Builders.RequestModelBuilder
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
        private  InputRequest BuildValidModelNonCache()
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
