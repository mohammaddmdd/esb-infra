using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Bi.CardReports.Models;

namespace Test.Unit.Mediators.Bi.CardReports.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                DateFrom = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                DateTo = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                Action = "1005",
                CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
            };
        }
    }
}
