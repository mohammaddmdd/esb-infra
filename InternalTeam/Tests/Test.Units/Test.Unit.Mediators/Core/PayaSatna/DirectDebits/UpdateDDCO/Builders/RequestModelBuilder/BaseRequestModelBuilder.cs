using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Builders.RequestModelBuilder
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
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                EndToEndId = RandomGenerator.StringMaker.Get(),
                PreNotificationDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                PreNotificationId = RandomGenerator.StringMaker.Get(),
                PurposeCode = RandomGenerator.StringMaker.Get(),
                RequestCollectionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd"),
                AdditionalInformation = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.Get(),
                TransferMoneyBillNumber = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
