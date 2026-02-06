using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness.Builders.RequestModels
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
               BuyerNationalCode= RandomGenerator.StringMaker.GetNumeric(10),
               SellerNationalCode= RandomGenerator.StringMaker.GetNumeric(10),
               DocNumber= RandomGenerator.StringMaker.Get(),
               DocumentDate= RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
               SellTRDId= RandomGenerator.LongMaker.Get()
            };
        }
    }
}
