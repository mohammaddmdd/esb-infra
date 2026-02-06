using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Models;
using Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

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

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                Identifier = RandomGenerator.StringMaker.Get(),
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat),
            };
        }
    }
}
