using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Cheque.PersistElectronicChequeBookRequest.Models;

namespace Test.Unit.Mediators.Core.Cheque.PersistElectronicChequeBookRequest.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                DepositNumber = RandomGenerator.StringMaker.Get(),
                PageCount = RandomGenerator.IntegerMaker.Get().ToString(),
                ChequeBookTypeCode = RandomGenerator.StringMaker.Get(),
                BankCode = RandomGenerator.IntegerMaker.Get().ToString(),
                BranchCode = RandomGenerator.IntegerMaker.Get().ToString(),
                CurrencySwiftCode = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
