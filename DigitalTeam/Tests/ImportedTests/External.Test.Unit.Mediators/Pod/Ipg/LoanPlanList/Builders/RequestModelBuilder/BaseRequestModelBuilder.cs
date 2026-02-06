using Mediator.Ex.PodIpg.LoanPlanList.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.LoanPlanList.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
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

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Id = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get(),
                Active = RandomGenerator.StringMaker.Get(),
                CreateDateFrom = RandomGenerator.DateTimeMaker.GetMiladi().ToString(),
                CreateDateTo = RandomGenerator.DateTimeMaker.GetMiladi().ToString(),
                Creator = RandomGenerator.StringMaker.Get(),
                GrantorId = RandomGenerator.StringMaker.Get(),
                ContractId=RandomGenerator.StringMaker.Get(),
                InterestRate = RandomGenerator.StringMaker.Get(),
                Useable = RandomGenerator.StringMaker.Get(),
                CardAccountGroupCode = RandomGenerator.StringMaker.Get(),
                Offset = RandomGenerator.IntegerMaker.Get(),
                Size = RandomGenerator.IntegerMaker.Get()
            };
        }
    }
}
