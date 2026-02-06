using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Builders.RequestModelBuilder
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
                FileNumber = RandomGenerator.StringMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.GetNumeric(10),
                Location= RandomGenerator.StringMaker.Get()
            };
        }
    }
}
