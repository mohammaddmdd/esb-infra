using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode.Builders.ResponseModelBuilder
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
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildWhenBranchCodeHasInvalidCharacters()
                    },
                       new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildWhenInvalidBranchCode()
                    },
                };
                return theoryData;
            }
        }
        #region PrivateMethods
        
        private static string BuildWhenBranchCodeHasInvalidCharacters()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>MA_06</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildWhenInvalidBranchCode()
        {
            return $@"<com.fanap.business.management.valueobjects.ReceiveBranchInfoServiceResultVO>
  <rsCode>-1</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.management.valueobjects.ReceiveBranchInfoServiceResultVO>";
        }
        #endregion
    }
}

