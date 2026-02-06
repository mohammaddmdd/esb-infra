using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalize.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalize.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessTestModel { get; }
        public static ResponseTest UnsuccessTestInvalidModel { get; }

        static BaseResponseModelBuilder()
        {
            SuccessTestModel = BuildSuccessModel();
            UnsuccessTestInvalidModel = BuildInvalidModel();
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest
            {
                ResCode = 1,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = new InfoResponseTest
                {                    
                    MultiSignedPdf = RandomGenerator.StringMaker.Get()
                }
            };
        }

        private static ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {
                ResCode = -32514,
                ResMessage = RandomGenerator.StringMaker.Get(),
                Info = null
            };
        }
    }
}
