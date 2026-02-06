using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Insurance.SodoorShakhsSales.Models;

namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales.Builders.RequestModelBuilder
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
                PaymentId = RandomGenerator.StringMaker.Get(),
                DestCommandID = RandomGenerator.IntegerMaker.Get(),
                CardNumber = RandomGenerator.StringMaker.Get(),
                BillIdentificationArg = RandomGenerator.StringMaker.Get(),
                PaymentIdentificationArg = RandomGenerator.StringMaker.Get(),
                Terminal = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163"),
                Amount = RandomGenerator.DecimalMaker.Get()
        
            };
        }
    }
}
