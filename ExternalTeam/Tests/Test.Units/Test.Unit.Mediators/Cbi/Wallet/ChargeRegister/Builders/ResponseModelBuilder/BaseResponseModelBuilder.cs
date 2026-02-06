using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }

        public static ResponseTest UnsuccessResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = SuccessResult();
            UnsuccessResponse = FailedBuilder();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },SuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static ResponseTest SuccessResult()
        {
            return new ResponseTest
            {
                Message = new MessageTest
                {
                    Data = new DataTest
                    {
                        ResultSet = new ResultSetTest
                        {
                            Output = new ResponseOutputTest
                            {
                                TryCount = RandomGenerator.IntegerMaker.Get(1, 10)
                            }
                        }
                    },
                    Result = new ResponseResultTest
                    {
                        ErrorCode = 0,
                        ErrorDesc = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }

        public static ResponseTest FailedBuilder()
        {
            return new ResponseTest
            {
                Message = new MessageTest
                {
                    Data = null,
                    Result = new ResponseResultTest
                    {
                        ErrorCode = 10202,
                        ErrorDesc = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }
    }
}
