using Mediator.Pichak.BranchStatus;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static RequestModel ValidModel { get; set; }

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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };
                return theoryData;
            }
        }

        private static RequestModel BuildValidModel()
        {
            return new RequestModel()
            {
                BranchUserId1 = RandomGenerator.StringMaker.Get(20),
                BranchUserId2 = RandomGenerator.StringMaker.Get(20),
                Description = RandomGenerator.StringMaker.Get(250),
                FromIban = RandomGenerator.StringMaker.Get(26),
                NewStatus = RandomGenerator.IntegerMaker.Get(01, 99),
                SayadId = RandomGenerator.StringMaker.Get(16),
            };
        }
    }
}
