using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Models;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Builders.ResponseModelBuilder
{
    public static class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }
        
        public static ResponseTest UnsuccessResponse { get; }

        public static ResponseCoreTest ResponseCoreSuccess { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = SuccessResult();
            UnsuccessResponse = FailedBuilder();
            ResponseCoreSuccess = ResponseCoreSuccessResult();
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
                                WalletInfo = new WalletInfoTest
                                {
                                    WalletNo = RandomGenerator.StringMaker.Get(26)
                                }
                            }
                        }
                    },
                    Result =  new ResponseResultTest
                    { 
                        ErrorCode= 0,
                        ErrorDesc= RandomGenerator.StringMaker.Get()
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
                        ErrorCode = RandomGenerator.IntegerMaker.Get(),
                        ErrorDesc = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }

        public static ResponseCoreTest ResponseCoreSuccessResult()
        {
            return new ResponseCoreTest
            {
                ResultData = new Models.SubModels.ResponseResultDataCoreTest
                {
                    CellPhoneNumber = "09121234567"
                }
            };
        }
    }
}
