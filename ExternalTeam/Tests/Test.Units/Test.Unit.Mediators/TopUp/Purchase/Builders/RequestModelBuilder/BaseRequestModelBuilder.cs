using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Purchase.Shared;
using Test.Unit.Mediators.TopUp.Purchase.Models;

namespace Test.Unit.Mediators.TopUp.Purchase.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest EbtekarValidModel { get; }
        public static InputRequestTest NotImplementedModel { get; }

        static BaseRequestModelBuilder()
        {
            EbtekarValidModel = BuildEbtekarValidModel();
            NotImplementedModel = BuildNotImplementedModel();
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

        public static TheoryData<InputTest> UnSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.IsNotPossibleToCallTheSelectedOrganization.ToSafeInt() }, NotImplementedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildEbtekarValidModel()
        {
            return new InputRequestTest()
            {
                Company = MediatorConstTest.EbtekarCode,
                Action=RandomGenerator.IntegerMaker.Get(1,2),
                TransactionId = RandomGenerator.StringMaker.Get(),
                MobileNumber = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                ProductId = RandomGenerator.StringMaker.Get(),
                NationalCode = RandomGenerator.StringMaker.Get(),
                Ebtekar = new Models.SubModels.EbtekarDataInputTest
                {
                    ExtSaleID = RandomGenerator.StringMaker.GetNumeric(10),
                    Operator = RandomGenerator.StringMaker.Get(5)
                }
            };
        }

        private static InputRequestTest BuildNotImplementedModel()
        {
            return new InputRequestTest()
            {
                Company = RandomGenerator.IntegerMaker.Get(1, 1),
                Action = null,
                TransactionId = RandomGenerator.StringMaker.Get(),
                MobileNumber = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                ProductId = RandomGenerator.StringMaker.Get(),
                NationalCode = RandomGenerator.StringMaker.Get(),
                Ebtekar = null
            };
        }
    }
}
