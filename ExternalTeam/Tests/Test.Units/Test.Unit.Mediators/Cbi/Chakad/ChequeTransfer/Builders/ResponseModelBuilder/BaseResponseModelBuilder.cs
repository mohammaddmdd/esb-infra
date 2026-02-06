using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Models.ResponseModels;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Shared;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }
        public static UnsuccessValidationResponseTest UnsuccessValidation { get; }
        public static UnsuccessResponseTest UnsuccessResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = BuildSuccessModel();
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
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },UnsuccessResponse.ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest { ResultCode = RandomGenerator.IntegerMaker.Get(1, 5) };
        }
        private static UnsuccessValidationResponseTest BuildUnsuccessValidationModel()
        {
            return new UnsuccessValidationResponseTest()
            {
                ErrorCode = ChakadChequeTransferConsts.Sys101,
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
                ErrorCode = ChakadChequeTransferConsts.Sys101,
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
