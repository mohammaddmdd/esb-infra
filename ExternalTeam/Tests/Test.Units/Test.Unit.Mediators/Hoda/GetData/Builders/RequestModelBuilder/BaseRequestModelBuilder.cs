using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Hoda.GetData.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Hoda.GetData.Builders.RequestModelBuilder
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
                SpReqId = ValidTestData.TransactionId,
                RefID = "390c6116-a614-4215-a376fb452f82",
                AuthAssertion = "qwertyuiop875254zxcdfvgbhnjklzxcvbnm,edfvb4wezsdxrctfgyvhyjuklipoo",
            };
        }
    }
}
