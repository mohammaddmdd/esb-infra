using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                FileNumber = RandomGenerator.StringMaker.Get(),
                CardNumber = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.GetNumeric(16),
                ClientType = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty)
            };
        }
    }
}
