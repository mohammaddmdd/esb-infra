using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTestModel ValidModel { get; }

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

        private static InputRequestTestModel BuildValidModel()
        {
            return new InputRequestTestModel()
            {
                CustomerNumber = RandomGenerator.StringMaker.Get(),
                FileNumber = RandomGenerator.StringMaker.Get(),
                FirstIndex = RandomGenerator.StringMaker.GetNumeric(10),
                MaxCount = RandomGenerator.StringMaker.GetNumeric(10),
                LoanTypeCode = RandomGenerator.StringMaker.Get(),
                StatusId = RandomGenerator.StringMaker.GetNumeric(10),
                BranchGroupCode = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}