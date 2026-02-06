using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                TransactionId = "C5163-E7573b2a259814a7c93f6373dd81ed1ea-20210626145235615-3411",
                ShaparakTID = RandomGenerator.StringMaker.Get(8),
                RegistrationDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                Amount = RandomGenerator.LongMaker.Get(1,90000),
                RegisterDate= RandomGenerator.StringMaker.GetDateTimeNow(),
            };
        }
    }
}
