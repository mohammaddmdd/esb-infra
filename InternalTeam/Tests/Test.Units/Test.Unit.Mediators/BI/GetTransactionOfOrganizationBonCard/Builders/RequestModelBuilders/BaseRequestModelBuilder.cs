using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss"),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss"),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                TransactionTypeCode = RandomGenerator.StringMaker.Get(),
                ResultCode = RandomGenerator.StringMaker.Get(),
                OrganizationId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}