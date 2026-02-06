using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.TransactionNotFound.ToSafeInt() }, BuildUnsuccessResponseWhenTransactionIdIsInCorrect()),
                };
            }
        }

        public static TheoryData<InputTest> ValidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessResponse()),
                   
                };
            }
        }

        #region PrivateMethods
        private static string BuildUnsuccessResponseWhenTransactionIdIsInCorrect()
        {
            return $@"[]";
        }

        private static string BuildSuccessResponse()
        {
         return $@"[{{""DateTime"":""{RandomGenerator.StringMaker.Get()}"",
        ""CustomerNumber"":""{RandomGenerator.StringMaker.Get()}"",
        ""State"":""{RandomGenerator.StringMaker.Get()}"",
        ""Description"":""{RandomGenerator.StringMaker.Get()}"",
        ""LineCount"":""{RandomGenerator.StringMaker.Get()}"",
        ""TotalAmount"":""{RandomGenerator.LongMaker.Get()}"",
        ""TotalCommissionACHAmount"":""{RandomGenerator.LongMaker.Get()}"",
        ""TotalCommissionSatnaAmount"":""{RandomGenerator.LongMaker.Get()}"",
        ""IsValidChecksum"":""{RandomGenerator.BoolMaker.Get()}"",
        ""ProgressState"":""{RandomGenerator.IntegerMaker.Get(1,4)}"",
        ""SourceDeposit"":""{RandomGenerator.StringMaker.Get()}"",
        ""RefundDeposit"":""{RandomGenerator.StringMaker.Get()}"",
        ""DiscountPercent"":""{RandomGenerator.StringMaker.Get()}"",
        ""SourceDepositCommission"":""{RandomGenerator.StringMaker.Get()}"",
        ""Checksum"":""{RandomGenerator.StringMaker.Get()}"",
        ""ErrorFilePath"":""{RandomGenerator.StringMaker.Get()}"",
        ""TransactionId"":""{RandomGenerator.StringMaker.Get()}"",
        ""IsSuccess"":""{RandomGenerator.BoolMaker.Get()}"",
        ""RsCode"":1,
        ""Message"":""{RandomGenerator.StringMaker.Get()}""}}]";

        }
       
        #endregion
    }
}
