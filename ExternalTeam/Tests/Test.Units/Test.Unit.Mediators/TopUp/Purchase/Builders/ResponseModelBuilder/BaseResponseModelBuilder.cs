using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Purchase.Models;
using Test.Unit.Mediators.TopUp.Purchase.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Purchase.Builders.ResponseModelBuilder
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
                IsSuccess=true,
                RsCode=1,
                Message = RandomGenerator.StringMaker.Get(),
                ResultData =new ResponseDataTest
                {
                    SaleID = RandomGenerator.StringMaker.Get(),
                    Operator = RandomGenerator.StringMaker.Get(),
                }
            };
        }

        private static ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {
                IsSuccess = false,
                RsCode = 0,
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = new ResponseDataTest
                {
                    SaleID = null,
                    Operator = RandomGenerator.StringMaker.Get(),
                }
            };
        }
    }
}
