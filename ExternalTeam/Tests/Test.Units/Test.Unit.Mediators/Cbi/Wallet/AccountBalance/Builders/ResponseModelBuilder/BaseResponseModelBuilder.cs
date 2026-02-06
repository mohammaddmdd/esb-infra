using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Providers;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models.SubModels;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Shared;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder : WalletProvider<ResponseTest>
    {
        public static ResponseTest SuccessTestModel { get; }
        public static ResponseTest UnsuccessTestInvalidModel { get; }

        public static CoreResponseTest ResponseCoreSuccess { get; }

        static BaseResponseModelBuilder()
        {
            BuildNullPerProeprties();
            SuccessTestModel = BuildSuccessModel();
            UnsuccessTestInvalidModel = BuildInvalidModel();
        }
        public static TheoryData<InputTest> SuccessNullPerPropertyModel
        {
            get
            {
                return SuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.SuccessResult);
            }
        }

        public static TheoryData<InputTest> UnsuccessNullPerPropertyModel
        {
            get
            {
                return UnsuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.UnknownError);
            }
        }

        public static TheoryData<InputTest> NullPerPropertyModel
        {
            get
            {
                return NullPerPropertyResponseModels.SetInputTest();
            }
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest
            {
                Message = new MessageTest()
                {
                    Data = {
                        OutParam=RandomGenerator.StringMaker.Get(30),
                        ResultSet=new ResultSetTest
                        {
                            Output=new OutputResponseTest()
                            {
                                AccountNo=RandomGenerator.StringMaker.GetNumeric(5),
                                AccountTitle=RandomGenerator.StringMaker.Get(),
                                AccountType=RandomGenerator.IntegerMaker.Get(1,20),
                                Actualbalance=RandomGenerator.IntegerMaker.Get(1000,9999),
                                HoldBalance=RandomGenerator.IntegerMaker.Get(1000,9999),
                                QuarterBalance=RandomGenerator.IntegerMaker.Get(1000,9999),
                                TotalAmount=RandomGenerator.IntegerMaker.Get(1000,9999)
                            }
                        },
                    },
                    Result = new ResponseResultTest()
                    {
                        ErrorCode = (int)WalletRsCodeType.SuccessResult,
                        ErrorDesc = RandomGenerator.StringMaker.Get(30),
                    }
                }
            };
        }
        private static ResponseTest BuildInvalidModel()
        {
            return new ResponseTest
            {
                Message = new MessageTest()
                {
                    Data = null,
                    Result = new ResponseResultTest()
                    {
                        ErrorCode = (int)Faker.Enum.Random<WalletRsCodeType>(),
                        ErrorDesc = RandomGenerator.StringMaker.Get(30),
                    }
                }
            };
        }
    }
}
