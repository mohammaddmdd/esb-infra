using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile.Builders.ResponseModelBuilder
{

    public class BaseResponseModelBuilder
    {
        public static FailedValidationResponseModel ValidFailedModel { get; }
        public static FailedResponseModel FailedDataModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedValidationModel();
            FailedDataModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> FailedValidationModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },ValidFailedModel.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },FailedDataModel.ToJson())
                };

                return theoryData;
            }
        }

        private static FailedValidationResponseModel BuildFailedValidationModel()
        {
            return new FailedValidationResponseModel()
            {
                ErrorCode = "SYS101",
                ErrorMessage = new Dictionary<string, string>()
               {
                   { "accountOwners[0].idType", "must not be empty" },
                   {"accountOwners[0].shahabId", "shahab id is not valid" }
               }
            };
        }

        private static FailedResponseModel BuildFailedModel()
        {
            return new FailedResponseModel()
            {
                ErrorCode = "SYS101",
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
