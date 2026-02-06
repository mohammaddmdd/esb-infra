using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.InputRequests;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace Digital.Test.Unit.Mediators.PodDgt.Siagh.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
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
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                BlockerId = RandomGenerator.IntegerMaker.Get().ToString(),
                BlockLetterCause = RandomGenerator.StringMaker.Get(),
                BlockLetterNumber = RandomGenerator.StringMaker.Get(),
                BlockId = RandomGenerator.StringMaker.Get(),
                Currency = RandomGenerator.StringMaker.Get(),
                FromAmount = RandomGenerator.StringMaker.Get(),
                FromDate = RandomGenerator.DateTimeMaker.GetPersianDateTime(),
                Iban = "IR" + RandomGenerator.IntegerMaker.Get(900000000, 999999999),
                Offset = RandomGenerator.IntegerMaker.Get().ToString(),
                Size = RandomGenerator.IntegerMaker.Get().ToString(),
                Status = RandomGenerator.StringMaker.Get(),
                ToAmount = RandomGenerator.StringMaker.Get(),
                ToDate = RandomGenerator.DateTimeMaker.GetPersianDateTime(),
                TransactionId = RandomGenerator.StringMaker.Get(),
                Type = RandomGenerator.StringMaker.Get(),
                UnblockerId = RandomGenerator.IntegerMaker.Get().ToString(),
                UnblockLetterCause = RandomGenerator.StringMaker.Get(),
                UnblockLetterNumber = RandomGenerator.StringMaker.Get(),
                UserId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
