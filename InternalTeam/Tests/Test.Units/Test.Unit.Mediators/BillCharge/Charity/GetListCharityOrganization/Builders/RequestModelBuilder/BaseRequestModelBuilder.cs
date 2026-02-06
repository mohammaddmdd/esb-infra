using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Models;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get;}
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
        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                ClientGuid = RandomGenerator.StringMaker.Get(),
                TerminalType = RandomGenerator.StringMaker.Get(),
                Sender = RandomGenerator.StringMaker.Get(),
                ProductId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}