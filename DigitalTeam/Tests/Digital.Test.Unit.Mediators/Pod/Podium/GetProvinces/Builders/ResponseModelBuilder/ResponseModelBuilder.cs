using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.GetProvinces.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProvinces.Builders.ResponseModelBuilder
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
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(5),
                HasError = true,
                Result = null,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
