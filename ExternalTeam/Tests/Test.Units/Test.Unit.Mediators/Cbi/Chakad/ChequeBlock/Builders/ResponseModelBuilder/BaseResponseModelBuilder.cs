using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Shares;
using Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.ResponseModels.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static UnsuccessValidationResponseTest UnsuccessValidation { get; }
        public static UnsuccessResponseTest UnsuccessResponse { get; }

        static BaseResponseModelBuilder()
        {
            UnsuccessValidation = BuildUnsuccessValidationModel();
            UnsuccessResponse = BuildUnsuccessModel();
        }


        public static TheoryData<InputTest> FailedValidationModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },UnsuccessValidation.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },UnsuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        private static UnsuccessValidationResponseTest BuildUnsuccessValidationModel()
        {
            return new UnsuccessValidationResponseTest()
            {
                ErrorCode = ChequeBlockConst.Sys101,
                ErrorMessage = new Dictionary<string, string>()
               {
                   { $"{RandomGenerator.StringMaker.Get()}[0].{RandomGenerator.StringMaker.Get()}", RandomGenerator.StringMaker.Get() }
               }
            };
        }

        private static UnsuccessResponseTest BuildUnsuccessModel()
        {
            return new UnsuccessResponseTest()
            {
                ErrorCode = ChequeBlockConst.Sys101,
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
