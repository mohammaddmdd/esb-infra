
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusRequest.Builders
{
    public class TransactionResult 
    {
        public static string BuildTransactionResultWithNoRecord
        {
            get
            {
                return $@"{{""IsSuccess"":false,""RsCode"":1108,""Message"":""تراکنش یافت نشد"",""ResultData"":null}}";
            }  
        }

        public static string BuildTransactionResultWithReversedState
        {
            get
            {
                return $@"{{""IsSuccess"":true,
                            ""RsCode"":1,
                            ""Message"":""عمليات با موفقيت انجام شد"",
                            ""ResultData"":{{
                                    ""TransactionCode"":null,
                                    ""TransactionDate"":""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
                                    ""TransactionStatus"":4,
                                    ""TransactionKind"":10006,
                                    ""DocumentNumber"":null}}}}";
            }
        }

        public static string BuildTransactionResultWithInProgressState
        {
            get
            {
                return $@"{{""IsSuccess"":true,
                            ""RsCode"":1,
                            ""Message"":""عمليات با موفقيت انجام شد"",
                            ""ResultData"":{{
                                    ""TransactionCode"":null,
                                    ""TransactionDate"":""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
                                    ""TransactionStatus"":3,
                                    ""TransactionKind"":10007,
                                    ""DocumentNumber"":null}}}}";
            }
        }

        public static string BuildTransactionResultWithSuccessStateSatna
        {
            get
            {
                return $@"{{""IsSuccess"":true,
                            ""RsCode"":1,
                            ""Message"":""عمليات با موفقيت انجام شد"",
                            ""ResultData"":{{
                                    ""TransactionCode"":""{RandomGenerator.StringMaker.Get()}"",
                                    ""TransactionDate"":""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
                                    ""TransactionStatus"":5,
                                    ""TransactionKind"":10007,
                                    ""DocumentNumber"":null}}}}";
            }
        }

        public static string BuildTransactionResultWithSuccessStatePaya
        {
            get
            {
                return $@"{{""IsSuccess"":true,
                            ""RsCode"":1,
                            ""Message"":""عمليات با موفقيت انجام شد"",
                            ""ResultData"":{{
                                    ""TransactionCode"":""{RandomGenerator.StringMaker.Get()}"",
                                    ""TransactionDate"":""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
                                    ""TransactionStatus"":1,
                                    ""TransactionKind"":10006,
                                    ""DocumentNumber"":null}}}}";
            }
        }

        public static string BuildTransactionResultWithSuccessStateIssueDocument
        {
            get
            {
                return $@"{{""IsSuccess"":true,
                            ""RsCode"":1,
                            ""Message"":""عمليات با موفقيت انجام شد"",
                            ""ResultData"":{{
                                    ""TransactionCode"":""{RandomGenerator.StringMaker.Get()}"",
                                    ""TransactionDate"":""{RandomGenerator.DateTimeMaker.GetMiladi()}"",
                                    ""TransactionStatus"":1,
                                    ""TransactionKind"":10004,
                                    ""DocumentNumber"":""{RandomGenerator.StringMaker.Get()}""}}}}";
            }
        }
    }
}
