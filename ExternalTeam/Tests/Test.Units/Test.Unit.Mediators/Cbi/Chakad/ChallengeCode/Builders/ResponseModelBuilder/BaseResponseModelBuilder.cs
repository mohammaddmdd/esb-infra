using System;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.ResponseModelBuilder
{
    internal class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }

        public static UnsuccessResponseTest UnsuccessResponse { get; }

        public static UnsuccessValidationResponseTest UnsuccessValidationResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = SuccessModelBuilder();
            UnsuccessResponse = FailedModelBuilder();
            UnsuccessValidationResponse = ValidationFailedModelBuilder();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },SuccessResponse.ToJson())
                };

                return theoryData;
            }
        }


        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },UnsuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> ValidationFailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{ RsCodeResource.UnknownError.ToSafeInt() } , UnsuccessValidationResponse.ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseTest SuccessModelBuilder()
        {
            return new ResponseTest
            {
                ActivationTicketId = RandomGenerator.StringMaker.Get(),
                ChallengeCode = RandomGenerator.StringMaker.Get(),
            };
        }        

        private static UnsuccessResponseTest FailedModelBuilder()
        {
            return new UnsuccessResponseTest()
            {
                ErrorCode = RandomGenerator.StringMaker.Get(),
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }

        private static UnsuccessValidationResponseTest ValidationFailedModelBuilder()
        {
            return new UnsuccessValidationResponseTest()
            {
                ErrorCode = "SYS101",
                ErrorMessage = new Dictionary<string, string>()
                {
                   { "accountOwners[0].idType", "must not be empty" },
                   {"accountOwners[0].shahabId", "shahab id is not valid" }
                }
            };
        }
    }
}
