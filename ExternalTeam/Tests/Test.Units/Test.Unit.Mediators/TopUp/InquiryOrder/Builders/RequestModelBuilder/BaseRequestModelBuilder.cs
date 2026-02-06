using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.InquiryOrder.Shares;
using Test.Unit.Mediators.TopUp.InquiryOrder.Models;

namespace Test.Unit.Mediators.TopUp.InquiryOrder.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            EbtekarValidModel = BuildEbtekarValidModel();
        }

        public static InputRequestTest EbtekarValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, EbtekarValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildEbtekarValidModel()
        {
            return new InputRequestTest()
            {
                Company = MediatorConstTest.EbtekarCode,
                Ebtekar = new Models.SubModels.EbtekarDataTest
                {
                    SaleID = RandomGenerator.StringMaker.GetNumeric(10),
                    Operator = RandomGenerator.StringMaker.Get(5)
                }
            };
        }
    }
}
