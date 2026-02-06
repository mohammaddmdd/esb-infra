using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry.Builders.RequestModelBuilders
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
                Type = RandomGenerator.StringMaker.Get(5),
                Parameter = RandomGenerator.StringMaker.GetNumeric(11),
                Info = RandomGenerator.StringMaker.Get(0),
                SecondParameter = RandomGenerator.StringMaker.Get(0),
            };
        }
    }
}