using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Insurance.InquirySalesTransaction.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.TransactionNotFound.ToInt() },
                        RequestBody = BuildTransactionIdNotFound()
                    } 
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildTransactionIdNotFound()
        {
            return $@"[]";

        }

        #endregion
    }
}
