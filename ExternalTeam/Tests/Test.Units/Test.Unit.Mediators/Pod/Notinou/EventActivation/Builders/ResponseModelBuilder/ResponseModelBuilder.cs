using Mediator.Dgt.PodNotinou.EventActivation.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Notinou.EventActivation.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        private static Response BuildFailedModel()
        {
            return new Response
            {
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(0, 0),
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(3),
                HasError = true,
                TotalCount = RandomGenerator.LongMaker.Get(0, 0),
                Price = RandomGenerator.LongMaker.Get(0, 0),
                Content = null
            };
        }
    }
}
