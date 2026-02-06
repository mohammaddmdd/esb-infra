using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Confirmation.Models;
using Test.Unit.Mediators.TopUp.Confirmation.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Confirmation.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest EbtekarValidModel { get; }
        
        static BaseRequestModelBuilder()
        {
            EbtekarValidModel = BuildEbtekarValidModel();            
        }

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
                Company = 2,
                Ebtekar = new EbtekarDataInputTest
                {
                    SaleID = RandomGenerator.StringMaker.GetNumeric(10)
                }
            };
        }        
    }
}