using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ipg.BillPayment.Models;
using Xunit;
using System;

namespace Test.Unit.Mediators.Ipg.BillPayment.Builders.RequestModels
{
    public abstract class BaseRequestModelBuilder
    {
        public static BillPaymentRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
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

        private static BillPaymentRequest BuildValidModel()
        {
            Array values = Enum.GetValues(typeof(ModernTerminal));
            Random random = new Random();

            return new BillPaymentRequest
            {
                MerchantCode = RandomGenerator.IntegerMaker.Get(),
                TerminalCode = RandomGenerator.IntegerMaker.Get(),
                CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
                Pin2 = RandomGenerator.StringMaker.Get(10),
                Cvv2 = RandomGenerator.StringMaker.Get(3),
                ExpireMonth = RandomGenerator.StringMaker.GetNumeric(2),
                ExpireYear = RandomGenerator.StringMaker.GetNumeric(2),
                BillIdentificationArg = RandomGenerator.StringMaker.Get(),
                PaymentIdentificationArg = RandomGenerator.StringMaker.Get(),
                Email = RandomGenerator.StringMaker.Get(),
                Mobile = RandomGenerator.StringMaker.Get(),
                ClientIP = RandomGenerator.StringMaker.Get(),
                Terminal = ((ModernTerminal)values.GetValue(random.Next(values.Length))).ToString(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163"),
                DestCommandID = RandomGenerator.IntegerMaker.Get(),
                TransactionDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss"),
                IsUndefinedBill = RandomGenerator.BoolMaker.Get(),
                Amount = RandomGenerator.DecimalMaker.Get(),
                AppName = RandomGenerator.StringMaker.Get(),
                PinBlock = RandomGenerator.StringMaker.Get(),
                Track2 = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
