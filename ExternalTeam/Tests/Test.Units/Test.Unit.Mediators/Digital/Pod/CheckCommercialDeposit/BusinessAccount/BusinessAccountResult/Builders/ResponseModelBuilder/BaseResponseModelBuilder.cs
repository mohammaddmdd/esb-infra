using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models.SubModels;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        static BaseResponseModelBuilder()
        {
            ValidAddress = BuildValidAddress();
            SuccessResponseModel = BuildSuccessResponseModel();
            FailedResponseRsCode0 = BuildFailedResponseRsCode0();
            FailedResponseRsCode2941 = BuildFailedResponseRsCode2941();
        }

        public static string ValidAddress { get; }
        public static ResponseTest SuccessResponseModel { get; }
        public static ResponseTest FailedResponseRsCode0 { get; }
        public static ResponseTest FailedResponseRsCode2941 { get; }


        private static string BuildValidAddress() => $"http://localhost:12000/BusinessAccountPod/{RandomGenerator.StringMaker.Get(26)}/{RandomGenerator.IntegerMaker.Get(1, 1)}";
        private static ResponseTest BuildSuccessResponseModel()
        {
            return new ResponseTest()
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 1,
                ResultData = new ResultDataResponseTest()
                {
                    Result = new ResultResponseTest()
                    { 
                        DepositState = "PERSONAL_ACCOUNT"
                    }                    
                }
            };
        }

        private static ResponseTest BuildFailedResponseRsCode0()
        {
            return new ResponseTest()
            {
                IsSuccess = false,
                RsCode = 0,
                Message = RandomGenerator.StringMaker.Get()
            };
        }

        private static ResponseTest BuildFailedResponseRsCode2941()
        {
            return new ResponseTest()
            {
                IsSuccess = false,
                RsCode = 2941,
                Message = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
