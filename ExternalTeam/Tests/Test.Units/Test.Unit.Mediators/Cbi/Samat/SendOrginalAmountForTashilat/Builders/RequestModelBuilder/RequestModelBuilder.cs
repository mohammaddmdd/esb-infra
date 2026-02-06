using Mediator.Ex.Samat.SendOrginalAmountForTashilat.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        #region Properties
        public static InputRequest ValidModel { get; }
        #endregion

        #region Constructor
        static RequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

        public static TheoryData<InputTest> SuccessfullyTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, RequestModelBuilder.ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                ArzCode = RandomGenerator.StringMaker.Get(),
                ArzRate = RandomGenerator.StringMaker.Get(),
                BankCode = RandomGenerator.StringMaker.Get(),
                BenefitAmount = RandomGenerator.StringMaker.Get(),
                ContractType = RandomGenerator.StringMaker.Get(),
                OrginalAmount = RandomGenerator.StringMaker.Get(),
                PaymentAmount = RandomGenerator.StringMaker.Get(),
                PaymentCount = RandomGenerator.StringMaker.Get(),
                RequestNum = RandomGenerator.StringMaker.Get(),
                ShobeCode = RandomGenerator.StringMaker.Get(),
                VarizDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                VarizType = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
