using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.PayaSatna.SearchSatnaDetails.Models;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchSatnaDetails.Builders.RequestModelBuilder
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
                BranchCode = RandomGenerator.StringMaker.Get(),
                RequestFromDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                RequestToDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                FromAmount = RandomGenerator.StringMaker.GetNumeric(10),
                ToAmount = RandomGenerator.StringMaker.GetNumeric(10),
                FirstResult = RandomGenerator.IntegerMaker.Get(),
                MaxResult = RandomGenerator.IntegerMaker.Get(),
                SourceDepositNumberOrIban = RandomGenerator.StringMaker.Get(),
                TransactionNumber = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.StringMaker.Get(),
                DestinationIban = RandomGenerator.StringMaker.Get(),
                UserReferenceNumber = RandomGenerator.StringMaker.Get(),
                ReceiverFirstName = RandomGenerator.StringMaker.Get(),
                ReceiverLastName = RandomGenerator.StringMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                TypeId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
