using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.TransactionNotFound.ToInt() },
                        RequestBody = BuildWhenNoRecordFound()
                    }
                };
                return theoryData;
            }
        }
        #region PrivateMethods
        
        private static string BuildWhenNoRecordFound()
        {
            return $@"[]";
        }
        #endregion
    }
}

