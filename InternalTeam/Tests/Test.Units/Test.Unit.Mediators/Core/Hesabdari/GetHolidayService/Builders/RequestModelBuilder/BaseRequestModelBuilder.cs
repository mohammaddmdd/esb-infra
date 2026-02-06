using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Hesabdari.GetHolidayService.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Hesabdari.GetHolidayService.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                Date = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")
            };
        }

        public static InputTest SuccessModel
        {
            get
            {
                return InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson());
            }
        }
    }
}
