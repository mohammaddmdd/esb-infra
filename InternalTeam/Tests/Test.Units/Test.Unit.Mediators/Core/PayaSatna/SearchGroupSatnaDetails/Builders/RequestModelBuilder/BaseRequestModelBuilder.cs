using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Builders.RequestModelBuilder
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
                FromTransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                ToTransactionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                AsyncTrackerId = RandomGenerator.StringMaker.Get()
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
