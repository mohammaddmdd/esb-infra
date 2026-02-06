using Mediator.Dgt.PodNotinou.GetProfileActions.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.GetProfileActions.Builders.RequestModelBuilder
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
                PrimaryId = RandomGenerator.StringMaker.Get(),
                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                Owner = RandomGenerator.BoolMaker.Get(),
                SecondaryId = RandomGenerator.StringMaker.Get(),
                SecondaryIdType = RandomGenerator.StringMaker.Get(),
                EventId = RandomGenerator.LongMaker.Get()
            };
        }
    }
}
