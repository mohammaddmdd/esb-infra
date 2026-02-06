using Digital.Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.ApplyVoucher.Models;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher.Builders.ResponseModelBuilders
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
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }

    }
}
