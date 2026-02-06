using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.CreditCard.CreditTransactionRequestInfo.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response FailedModel { get; }

        public Response ThirdPartyFailedModel { get; }

        public ResponseModelBuilder()
        {
            FailedModel = BuildFailedModel();
            ThirdPartyFailedModel = BuildUnsuccessInvalidRefrenceNumberModel();
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                ServiceRsCode = 123456789,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get()
            };
        }
        private static Response BuildUnsuccessInvalidRefrenceNumberModel()
        {
            return new Response()
            {
                ServiceRsCode = 276,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get() , 
                Message = RandomGenerator.StringMaker.Get()

            };
        }
    }
}
