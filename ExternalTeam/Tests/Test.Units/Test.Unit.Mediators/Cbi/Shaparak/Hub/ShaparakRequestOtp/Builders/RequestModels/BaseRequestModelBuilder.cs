using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Builders.RequestModels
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
                AcceptorCode = RandomGenerator.StringMaker.GetNumeric(15),
                AcceptorName = RandomGenerator.StringMaker.Get(20),
                AccessAddress = RandomGenerator.StringMaker.Get(10),
                Amount = RandomGenerator.LongMaker.Get(1, 1000),
                ApprovalCode = RandomGenerator.StringMaker.GetNumeric(8),
                CardId = RandomGenerator.StringMaker.GetNumeric(16),
                DestinationPAN = RandomGenerator.StringMaker.GetNumeric(16),
                Iin = RandomGenerator.StringMaker.GetNumeric(9),
                RefrenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                SeqNumber = RandomGenerator.IntegerMaker.Get(1, 100),
                SourcePAN = RandomGenerator.StringMaker.GetNumeric(16),
                TerminalNumber = RandomGenerator.StringMaker.GetNumeric(8),
                TerminalType = RandomGenerator.IntegerMaker.Get(5, 7),
                TrackingNumber = RandomGenerator.StringMaker.GetNumeric(8),
                TransactionType = RandomGenerator.IntegerMaker.Get(0, 5)
            };
        }
    }
}
