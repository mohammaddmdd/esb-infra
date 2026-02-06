using System.Collections.Generic;
using Test.Unit.Mediators.BI.InquiryScore.Models;
using Test.Unit.Mediators.BI.InquiryScore.Models.ResponseModels;
using Test.Unit.Mediators.BI.InquiryScore.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.BI.InquiryScore.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessModel { get; set; }

        static BaseResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest()
            {
                Report = new List<ResponseReportTest>
                {
                    new ResponseReportTest
                    {
                        ToDate = RandomGenerator.StringMaker.Get(),
                        ReturnTerm = RandomGenerator.StringMaker.Get(),
                        FromDate = RandomGenerator.StringMaker.Get(),
                        DepositNumber = RandomGenerator.StringMaker.Get(),
                        AmountCalculated = RandomGenerator.StringMaker.Get(),
                        DepositLoanName = RandomGenerator.StringMaker.Get(),
                        DepositLoanType = RandomGenerator.StringMaker.Get(),
                        IsEditable = RandomGenerator.StringMaker.Get(),
                        LoanAmount = RandomGenerator.StringMaker.Get(),
                        LoanRate = RandomGenerator.StringMaker.Get(),
                        MaxLoanAmount = RandomGenerator.StringMaker.Get(),
                        Score = RandomGenerator.StringMaker.Get(),
                        WaitingTerm = RandomGenerator.StringMaker.Get(),
                        ErrorDesc = RandomGenerator.StringMaker.Get(),
                        ErrorCode = BIErrorCode.Success
                    }
                }
            };
        }

        protected static ResponseTest BuildSuccessBaseNullModel()
        {
            return new ResponseTest()
            {
                Report = new List<ResponseReportTest>
                {
                    new ResponseReportTest
                    {
                        ToDate = null,
                        ReturnTerm = null,
                        FromDate = null,
                        DepositNumber = null,
                        AmountCalculated = null,
                        DepositLoanName = null,
                        DepositLoanType = null,
                        ErrorDesc = null,
                        IsEditable = null,
                        LoanAmount = null,
                        LoanRate = null,
                        MaxLoanAmount = null,
                        Score = null,
                        WaitingTerm = null,
                        ErrorCode = BIErrorCode.Success
                    }
                }
            };
        }
    }
}