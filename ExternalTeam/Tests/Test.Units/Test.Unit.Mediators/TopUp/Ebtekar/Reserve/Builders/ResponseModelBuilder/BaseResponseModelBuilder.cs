using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Builders.ResponseModelBuilder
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
                SaleID = RandomGenerator.LongMaker.Get().ToString(),
                ResultCode = RandomGenerator.IntegerMaker.Get(0,0),
                ErrorMsg = RandomGenerator.StringMaker.Get(),
                Operator = RandomGenerator.StringMaker.Get(),
            };
        }

        private static ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {                
                ResultCode = 3,
                ErrorMsg = RandomGenerator.StringMaker.Get(),               
            };
        }        
    }
}
