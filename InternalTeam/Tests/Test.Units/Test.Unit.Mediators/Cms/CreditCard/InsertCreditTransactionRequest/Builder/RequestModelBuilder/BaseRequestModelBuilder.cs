using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Cms.CreditCard.InsertCreditTransactionRequest.Models;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Xunit;

namespace Test.Unit.Mediators.Cms.CreditCard.InsertCreditTransactionRequest.Builder.RequestModelBuilder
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
                Amount = RandomGenerator.DecimalMaker.Get(),
                BankId = RandomGenerator.StringMaker.Get(),
                CardPAN = RandomGenerator.StringMaker.Get(),
                DestCardPAN = RandomGenerator.StringMaker.Get(),
                FileNumber = RandomGenerator.StringMaker.Get(),
                IsReverse = RandomGenerator.BoolMaker.Get(),
                MainTransactionCounter = RandomGenerator.StringMaker.Get(),
                MainTransactionDate = RandomGenerator.StringMaker.Get(),
                MainTransactionIssuerBank = RandomGenerator.StringMaker.Get(),
                MainTransactionReceiverBank = RandomGenerator.StringMaker.Get(),
                MainTransactionType = RandomGenerator.StringMaker.Get(),
                TerminalId = RandomGenerator.StringMaker.Get(),
                TerminalType = RandomGenerator.IntegerMaker.Get(),
                TransactionDate = RandomGenerator.StringMaker.Get(),
                TransactionRefNumber = RandomGenerator.StringMaker.Get(),
                TransactionSequenceCounter = RandomGenerator.StringMaker.Get(),
                TransactionTime = RandomGenerator.StringMaker.Get(),
                TrxRequestIfxType = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }
}

