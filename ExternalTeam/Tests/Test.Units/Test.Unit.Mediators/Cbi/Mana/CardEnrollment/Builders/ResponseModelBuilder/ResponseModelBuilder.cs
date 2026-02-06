using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public SuccessResponseTestModel SuccessModel { get; }
        public FailedResponseTestModel FailedInvalidTraceModel { get; }
        public FailedResponseTestModel FailedInvalidPersonModel { get; }
        public FailedResponseTestModel FailedInvalidTraceAndPanModel { get; }
        public FailedResponseTestModel FailedInvalidPanModel { get; }
        public FailedResponseTestModel FailedInvalidSignatureModel { get; }


        public ResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
            FailedInvalidTraceModel = BuildFailedModelInvalidTrace();
            FailedInvalidPersonModel = BuildFailedModelInvalidPerson();
            FailedInvalidTraceAndPanModel = BuildFailedModelInvalidTraceAndPan();
            FailedInvalidPanModel = BuildFailedModelInvalidPan();
            FailedInvalidSignatureModel = BuildFailedModelInvalidSignature();
        }

        private SuccessResponseTestModel BuildSuccessModel()
        {
            return new SuccessResponseTestModel
            {
                Status = 0,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new SuccessResponseResultTest
                {
                    Trace = RandomGenerator.StringMaker.Get()
                }
            };
        }

        private FailedResponseTestModel BuildFailedModelInvalidTrace()
        {
            return new FailedResponseTestModel
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<FailedResponseResultTest>() { new FailedResponseResultTest { Code = "INVALID_VALUE", Param = "trace", Values = new List<object>() { RandomGenerator.IntegerMaker.Get() }, Description = RandomGenerator.StringMaker.Get() } }
            };
        }

        private FailedResponseTestModel BuildFailedModelInvalidPerson()
        {
            return new FailedResponseTestModel
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<FailedResponseResultTest>() { new FailedResponseResultTest { Code = "INVALID_PERSON", Param = "", Values = new List<object>() { "NAHAB-2" }, Description = RandomGenerator.StringMaker.Get() } }
            };
        }

        private FailedResponseTestModel BuildFailedModelInvalidTraceAndPan()
        {
            return new FailedResponseTestModel
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<FailedResponseResultTest>()
                {
                    new FailedResponseResultTest { Code = "INVALID_VALUE", Param = "trace", Values = new List<object>() { RandomGenerator.IntegerMaker.Get() }, Description = RandomGenerator.StringMaker.Get() },
                    new FailedResponseResultTest { Code = "INVALID_VALUE", Param = "encCardInfo.Pan", Values = new List<object>() { RandomGenerator.LongMaker.Get() }, Description = RandomGenerator.StringMaker.Get() }
                }
            };
        }

        private FailedResponseTestModel BuildFailedModelInvalidPan()
        {
            return new FailedResponseTestModel
            {
                Status = 400,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<FailedResponseResultTest>() { new FailedResponseResultTest { Code = "CARD_NOT_FOUND", Param = "", Values = new List<object>(), Description = RandomGenerator.StringMaker.Get() } }
            };
        }

        private FailedResponseTestModel BuildFailedModelInvalidSignature()
        {
            return new FailedResponseTestModel
            {
                Status = 401,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<FailedResponseResultTest>()
            };
        }
    }
}