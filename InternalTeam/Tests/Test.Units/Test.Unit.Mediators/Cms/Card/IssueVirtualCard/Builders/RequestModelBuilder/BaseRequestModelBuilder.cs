using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Models;

namespace Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Builders.RequestModelBuilder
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
                CustomerNumber = RandomGenerator.StringMaker.GetNumeric(10),
                CardGroupCode = RandomGenerator.StringMaker.GetNumeric(10),
                IsReal = RandomGenerator.BoolMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163")
            };
        }
    }
}
