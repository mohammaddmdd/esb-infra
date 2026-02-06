using AutoFixture;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.SetOrder.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.SetOrder.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : BaseModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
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
            var model = GetFullSuccessInputRequest(Fixture.Build<InputRequest>().Create());

            return (InputRequest)model;
        }
    }
}