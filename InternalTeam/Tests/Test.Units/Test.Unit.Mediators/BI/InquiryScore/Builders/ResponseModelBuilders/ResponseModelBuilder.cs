using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.InquiryScore.Models;
using Test.Unit.Mediators.BI.InquiryScore.Models.ResponseModels;
using Test.Unit.Mediators.BI.InquiryScore.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BI.InquiryScore.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static ResponseTest UnsuccessInvalidInstallmentRepaymentTypeModel { get; }

        public static ResponseTest UnsuccessUnknownErrorModel { get; }

        static ResponseModelBuilder()
        {
            UnsuccessInvalidInstallmentRepaymentTypeModel = BuildUnsuccessInvalidInstallmentRepaymentTypeModel();
            UnsuccessUnknownErrorModel = BuildUnsuccessUnknownErrorModel();
        }

        public static TheoryData<InputTest> SuccessNullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessBaseNullModel().ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessNullOrEmptyModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessNullReportModel().ToJson()),
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessEmptyReportModel().ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessInternalServerErrorModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessInternalServerErrorModel())
                };

                return theoryData;
            }
        }

        private static string BuildUnsuccessInternalServerErrorModel()
        {
            return "{\"Message\":\"یکخطاناشناختهرخداد.\",\"ErrorMessage\":\"ORA-01438:valuelargerthanspecifiedprecisionallowedforthiscolumn\\nORA-06512:at\\\"PRE_RPT_PAS.SP_DPST_LOAN_SCORE_PLAN\\\",line212\\nORA-01438:valuelargerthanspecifiedprecisionallowedforthiscolumn\\nORA-06512:at\\\"PRE_RPT_PAS.SP_DPST_LOAN_SCORE_PLAN\\\",line58\\nORA-06512:atline1.\",\"TrackingCode\":\"Rpt#77468e46-f28a-40b1-9c17-a242dde5938a\"}";
        }

        private static ResponseTest BuildUnsuccessInvalidInstallmentRepaymentTypeModel()
        {
            return new ResponseTest()
            {
                Report = new List<ResponseReportTest>
                {
                    new ResponseReportTest
                    {
                        ErrorCode = BIErrorCode.InvalidInstallmentRepaymentType
                    }
                }
            };
        }

        private static ResponseTest BuildUnsuccessUnknownErrorModel()
        {
            return new ResponseTest()
            {
                Report = new List<ResponseReportTest>
                {
                    new ResponseReportTest
                    {
                        ErrorDesc = RandomGenerator.StringMaker.Get(),
                        ErrorCode = BIErrorCode.NotExistErrorCode
                    }
                }
            };
        }

        private static ResponseTest BuildUnsuccessNullReportModel()
        {
            return new ResponseTest();
        }

        private static ResponseTest BuildUnsuccessEmptyReportModel()
        {
            return new ResponseTest()
            {
                Report = new List<ResponseReportTest>()
            };
        }
    }
}