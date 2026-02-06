using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public SuccessResponseTest SuccessModel { get; }
        public FailedResponseTest FailedInvalidTraceModel { get; }
        public FailedResponseTest FailedInvalidPersonModel { get; }
        public FailedResponseTest FailedInvalidTraceAndPanModel { get; }
        public FailedResponseTest FailedInvalidPanModel { get; }
        public FailedResponseTest FailedInvalidSignatureModel { get; }


        public ResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
            FailedInvalidTraceModel = BuildFailedModelInvalidTrace();
            FailedInvalidPersonModel = BuildFailedModelInvalidPerson();
            FailedInvalidTraceAndPanModel = BuildFailedModelInvalidTraceAndPan();
            FailedInvalidPanModel = BuildFailedModelInvalidPan();
            FailedInvalidSignatureModel = BuildFailedModelInvalidSignature();
        }

        private SuccessResponseTest BuildSuccessModel()
        {
            return new SuccessResponseTest
            {
                Status = 0,
                Description = RandomGenerator.StringMaker.Get(),
                SuccesResult = new SuccesResultTest
                {
                    Trace = RandomGenerator.StringMaker.Get(),
                    State = RandomGenerator.StringMaker.Get()
                }
            };
        }

        private FailedResponseTest BuildFailedModelInvalidTrace()
        {
            return new FailedResponseTest
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                FailedResult = new List<ErrorTest>() { new ErrorTest { Code = "INVALID_VALUE", Param = "trace", Values = new List<object>() { RandomGenerator.IntegerMaker.Get() }, Description = RandomGenerator.StringMaker.Get() } }
            };
        }

        private FailedResponseTest BuildFailedModelInvalidPerson()
        {
            return new FailedResponseTest
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                FailedResult = new List<ErrorTest>() { new ErrorTest { Code = "INVALID_PERSON", Param = "", Values = new List<object>() { "NAHAB-2" }, Description = RandomGenerator.StringMaker.Get() } }
            };
        }

        private FailedResponseTest BuildFailedModelInvalidTraceAndPan()
        {
            return new FailedResponseTest
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                FailedResult = new List<ErrorTest>()
                {
                    new ErrorTest { Code = "INVALID_VALUE", Param = "trace", Values = new List<object>() { RandomGenerator.IntegerMaker.Get() }, Description = RandomGenerator.StringMaker.Get() },
                    new ErrorTest { Code = "INVALID_VALUE", Param = "encCardInfo.Pan", Values = new List<object>() { RandomGenerator.LongMaker.Get() }, Description = RandomGenerator.StringMaker.Get() }
                }
            };
        }

        private FailedResponseTest BuildFailedModelInvalidPan()
        {
            return new FailedResponseTest
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                FailedResult = new List<ErrorTest>() { new ErrorTest { Code = "CARD_NOT_FOUND", Param = "", Values = new List<object>(), Description = RandomGenerator.StringMaker.Get() } }
            };
        }

        private FailedResponseTest BuildFailedModelInvalidSignature()
        {
            return new FailedResponseTest
            {
                Status = 401,
                Description = RandomGenerator.StringMaker.Get(),
                FailedResult = new List<ErrorTest>()
            };
        }
    }
}
