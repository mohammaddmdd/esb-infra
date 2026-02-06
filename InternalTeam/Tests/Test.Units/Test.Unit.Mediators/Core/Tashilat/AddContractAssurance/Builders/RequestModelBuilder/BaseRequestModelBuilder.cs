using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Tashilat.AddContractAssurance.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.AddContractAssurance.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputTest SuccessModel
        {
            get
            {
                return InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: ValidModel.ToJson(),
                        extraData: null);
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                CustomerNumber = RandomGenerator.StringMaker.GetNumeric(10),
                AssuranceTypeCode = RandomGenerator.StringMaker.GetNumeric(10),
                Price = RandomGenerator.StringMaker.GetNumeric(10),
                MortgageDuration = RandomGenerator.StringMaker.GetNumeric(10),
                MortgageStartDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                AttCode = RandomGenerator.ListMaker.GetString(2),
                AttValue = RandomGenerator.ListMaker.GetString(2)
            };
        }
    }
}
