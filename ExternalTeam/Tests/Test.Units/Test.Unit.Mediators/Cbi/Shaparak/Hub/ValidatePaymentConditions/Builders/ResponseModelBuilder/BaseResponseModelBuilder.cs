using Xunit;
using System;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Shared;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }
        public static ResponseTest InvalidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            InvalidModel = BuildInvalidModel();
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

        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },InvalidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseTest BuildValidModel()
        {
            var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                Status = 2,
                RegistrationDate = (DateTime.Now - dateTime).TotalMilliseconds,
                AdditionalResponseData = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                ApprovalCode = RandomGenerator.StringMaker.Get(),
                Errors = new List<ResponseErrorTest>()
            };
        }

        private static ResponseTest BuildInvalidModel()
        {
            var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return new ResponseTest
            {
                TrackingNumber = RandomGenerator.StringMaker.Get(),
                Status = 1,
                RegistrationDate = (DateTime.Now - dateTime).TotalMilliseconds,
                AdditionalResponseData = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                ApprovalCode = RandomGenerator.StringMaker.Get(),
                Errors = new List<ResponseErrorTest>()
                {
                    new ResponseErrorTest
                    {
                        ErrorCode = 7,
                        ErrorDescription = "Not enough resources",
                        ReferenceName = RandomGenerator.StringMaker.Get(),
                        OriginalValue = RandomGenerator.StringMaker.Get(),
                        ExtraData = RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }
    }
}
