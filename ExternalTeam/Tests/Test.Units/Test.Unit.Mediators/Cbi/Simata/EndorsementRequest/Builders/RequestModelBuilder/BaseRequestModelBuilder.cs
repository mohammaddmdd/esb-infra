using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel;

        static BaseRequestModelBuilder()
        {
            ValidModel = ValidModelBuilder();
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

        private static InputRequestTest ValidModelBuilder()
        {
            return new InputRequestTest()
            {
                IssuerNN = RandomGenerator.StringMaker.GetNumeric(10),
                IssuerSanaCode = RandomGenerator.StringMaker.Get(),
                IssuerCellphone = RandomGenerator.LongMaker.Get(),
                IssuerAccountNumber = RandomGenerator.StringMaker.Get(),    
                IssuerAddress = RandomGenerator.StringMaker.Get(),
                RecipientType = RandomGenerator.StringMaker.Get(),
                RecipientNN = RandomGenerator.StringMaker.GetNumeric(10),
                RecipientSanaCode = RandomGenerator.StringMaker.Get(),
                RecipientCellphone = RandomGenerator.LongMaker.Get(),
                RecipientFullName = RandomGenerator.StringMaker.Get(),
                RecipientAddress = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                PromissoryId = RandomGenerator.StringMaker.Get(),
                ClientInfo = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
