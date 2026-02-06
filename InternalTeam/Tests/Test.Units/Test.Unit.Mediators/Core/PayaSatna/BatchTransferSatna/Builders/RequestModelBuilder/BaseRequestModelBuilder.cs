using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                FileContent = RandomGenerator.StringMaker.Get(),
                FileUniqueIdentifier = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty),
                DetailType = RandomGenerator.StringMaker.GetNumeric(1),
                CommissionDepositNumber = RandomGenerator.StringMaker.Get(),
                SenderDepositNumber = RandomGenerator.StringMaker.Get(),
                SenderCustomerNumber = RandomGenerator.StringMaker.Get(),
                AsyncTrackerId = RandomGenerator.StringMaker.Get(),
            };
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
    }
}