using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Builders.RequestModelBuilder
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
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                SayadId = RandomGenerator.StringMaker.Get(),
                FirstIndex = RandomGenerator.IntegerMaker.Get(),
                RequestCount = RandomGenerator.IntegerMaker.Get(),
                Ascension = RandomGenerator.BoolMaker.Get()
            };
        }
    }
}
