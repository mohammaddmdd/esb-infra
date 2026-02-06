using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using Mediator.In.Cms.CreditTransactionRequestInfo.Models;
namespace Test.Unit.Mediators.Cms.CreditCard.CreditTransactionRequestInfo.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static Response ValidBaseNullModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidBaseNullModel = BuildBaseNullModel();
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                ServiceRsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.StringMaker.Get(),
                BankId = RandomGenerator.StringMaker.Get(),
                CardPan = RandomGenerator.StringMaker.Get(),
                TerminalId = RandomGenerator.StringMaker.Get(),
                TransactionDate = RandomGenerator.StringMaker.Get(),
                TransactionSequenceCounter = RandomGenerator.StringMaker.Get(),
                TransactionTime = RandomGenerator.StringMaker.Get(),
                TrxRequestIfxType = RandomGenerator.IntegerMaker.Get(),
            };
        }

        private static Response BuildBaseNullModel()
        {
            return new Response()
            {
                ServiceRsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ServiceRsCodeString = null,
                Message = null,
                Amount = null,
                BankId = null,
                CardPan = null,
                TerminalId = null,
                TransactionDate = null,
                TransactionSequenceCounter = null,
                TransactionTime = null,
                TrxRequestIfxType = null,
            };
        }
    }
}
