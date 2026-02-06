using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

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

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                BusinessActivation = RandomGenerator.BoolMaker.Get(),
                EventCategoryName= RandomGenerator.StringMaker.Get(),
                EventName= RandomGenerator.StringMaker.Get(),
                Offset = RandomGenerator.IntegerMaker.Get(),
                Owner = RandomGenerator.BoolMaker.Get(),
                PrimaryId = RandomGenerator.StringMaker.Get(),
                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                SecondaryId = RandomGenerator.StringMaker.Get(),
                SecondaryIdType = RandomGenerator.StringMaker.Get(),
                Size = RandomGenerator.IntegerMaker.Get(),
                WithContactInfo = RandomGenerator.BoolMaker.Get(),
            };
        }
    }
}
