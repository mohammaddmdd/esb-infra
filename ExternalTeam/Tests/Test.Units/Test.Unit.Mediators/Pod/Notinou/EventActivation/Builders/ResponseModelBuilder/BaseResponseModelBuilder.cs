using Mediator.Dgt.PodNotinou.EventActivation.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Notinou.EventActivation.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                Content = RandomGenerator.BoolMaker.Get(),
                ErrorCode = "0",
                HasError = false,
                TotalCount = RandomGenerator.LongMaker.Get(1, 1),
                Price = RandomGenerator.LongMaker.Get(0, 0)
            };
        }
    }
}
