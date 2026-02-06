using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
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
                Offset = RandomGenerator.IntegerMaker.Get(),
                Size = RandomGenerator.IntegerMaker.Get(1, 10),
                PrimaryId = RandomGenerator.StringMaker.Get(),
                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                Owner = RandomGenerator.BoolMaker.Get()
            };
        }
    }
}
