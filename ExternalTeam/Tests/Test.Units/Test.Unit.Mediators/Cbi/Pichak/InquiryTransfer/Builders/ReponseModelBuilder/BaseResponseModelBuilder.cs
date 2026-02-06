using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Builders.ReponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static TestSuccessResponse SuccessModel { get; }
        public static TestFailedResponse FailedResponse { get; }
        public static TestFailedValidationResponse FailedValidationResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
            FailedResponse = BuildFailureModel();
            FailedValidationResponse = BuildFailureValidationModel();
        }

        public static TheoryData<InputTest> SuccessTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },SuccessModel.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> FailedValidationTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },FailedValidationResponse.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> FailedTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.NotFound.ToSafeInt() },FailedResponse.ToJson())
                };

                return theoryData;
            }
        }


        public static TestSuccessResponse BuildSuccessModel()
        {
            return new TestSuccessResponse
            {
                amount = RandomGenerator.IntegerMaker.Get(),
                sayadId = RandomGenerator.StringMaker.Get(16),
                bankCode = RandomGenerator.StringMaker.Get(),
                branchCode = RandomGenerator.StringMaker.Get(),
                dueDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyMMdd"),
                description = RandomGenerator.StringMaker.Get(),
                serialNo = RandomGenerator.StringMaker.Get(),
                seriesNo = RandomGenerator.StringMaker.Get(),
                fromIban = RandomGenerator.StringMaker.Get(),
                giveBack = RandomGenerator.StringMaker.Get(),
                reason = RandomGenerator.StringMaker.Get(),
                currency = RandomGenerator.IntegerMaker.Get(),
                chequeStatus = RandomGenerator.IntegerMaker.Get(),
                chequeType = RandomGenerator.IntegerMaker.Get(),
                chequeMedia = RandomGenerator.IntegerMaker.Get(),
                blockStatus = RandomGenerator.IntegerMaker.Get(),
                guaranteeStatus = RandomGenerator.IntegerMaker.Get(),
                locked = RandomGenerator.IntegerMaker.Get(),
                curTransferDescription = RandomGenerator.StringMaker.Get(),
                curTransferReason = RandomGenerator.StringMaker.Get(),
                holders = new List<TestHolder> { TestHolder.Create() },
                receivers = new List<TestReceiver> { TestReceiver.Create() }
            };
        }
        public static TestFailedResponse BuildFailureModel()
        {
            return new TestFailedResponse
            {
                ErrorCode = InquiryTransferConsts.FailedErrCode,
                ErrorMessage = RandomGenerator.StringMaker.Get()
            };
        }
        public static TestFailedValidationResponse BuildFailureValidationModel()
        {
            return new TestFailedValidationResponse()
            {
                ErrorCode = InquiryTransferConsts.FailedValidationErrCode,
                ErrorMessage = new Dictionary<string, string>{
                                                        { PropertyPathHelper.GetFullPath<TestInputRequest>(x=>x.SayadId), "must not be empty" },
                                                        { PropertyPathHelper.GetFullPath<TestInputRequest>(x=>x.ShahabId), "must not be empty" },
                                                        { PropertyPathHelper.GetFullPath<TestInputRequest>(x=>x.IdCode) , "must not be empty" },
                                                        { PropertyPathHelper.GetFullPath<TestInputRequest>(x=>x.IdType) , "must not be empty" },
                                                  }
            };
        }
    }
}
