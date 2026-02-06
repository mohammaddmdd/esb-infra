using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Builders.RequestModels
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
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
            return new InputRequestTest
            {
                //TrackingNumber = RandomGenerator.StringMaker.GetNumeric(10),
                //ActionType = RandomGenerator.IntegerMaker.Get(0, 99),
                //MainPersonType = RandomGenerator.StringMaker.Get(),
                //MainNationalId = RandomGenerator.StringMaker.GetNumeric(10),
                //AgentPersonType = RandomGenerator.IntegerMaker.Get(0, 9),
                //AgentNationalId = RandomGenerator.StringMaker.GetNumeric(10),
                //Iban = RandomGenerator.StringMaker.Get(26),
                //Amount = RandomGenerator.LongMaker.Get(1, 999999999),
                //Localization = RandomGenerator.IntegerMaker.Get(0, 9),
                //CellphoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                //AccessAddress = RandomGenerator.StringMaker.Get(10)
            };
        }
    }
}
