using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                TransactionId = RandomGenerator.StringMaker.Get(10),
                CardId = RandomGenerator.StringMaker.Get(16),
                DestinationPAN = RandomGenerator.StringMaker.Get(16),
                Amount = RandomGenerator.LongMaker.Get(0,90000000),
                SpecialNumber = RandomGenerator.StringMaker.GetNumeric(5),
                SourceAddress = "192.168.10.100",
                Localization = Shared.LanguageEnum.En,
                AcceptorCode = RandomGenerator.StringMaker.GetNumeric(15),
                TerminalNumber = RandomGenerator.StringMaker.GetNumeric(8),
                TerminalType = Shared.ReqTerminalType.Mobile
            };
        }
    }
}
