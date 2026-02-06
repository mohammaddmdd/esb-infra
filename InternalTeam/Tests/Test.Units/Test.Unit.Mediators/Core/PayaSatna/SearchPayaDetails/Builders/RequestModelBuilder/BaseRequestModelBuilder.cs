using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Models;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Builders.RequestModelBuilder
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
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                FromTransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ToTransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                FromAmount = RandomGenerator.StringMaker.GetNumeric(10),
                ToAmount = RandomGenerator.StringMaker.GetNumeric(10),
                FirstResult = RandomGenerator.StringMaker.GetNumeric(10),
                MaxResult = RandomGenerator.StringMaker.GetNumeric(10),
                SourceDepositNumberOrIban = RandomGenerator.StringMaker.Get(),
                TransactionNumber = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.StringMaker.Get(),
                DestinationIban = RandomGenerator.StringMaker.Get(),
                FileUniqueIdentifier = RandomGenerator.StringMaker.Get(),
                ReceiverFirstName = RandomGenerator.StringMaker.Get(),
                ReceiverLastName = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get(),
                BankerId = RandomGenerator.StringMaker.Get(),
                Bank = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
