using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Builders.ResponseModelBuilder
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
                        RsCode = new[] {RsCodeResource.UnknownError.ToInt()},
                        RequestBody = BuildDupplicateFileUniqueIdentifier()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildDupplicateFileUniqueIdentifier()
        {
            return $@"<com.fanap.business.satna.valueobjects.RegisterGroupC2CMessageServiceVO>
  <rsCode>SATNA_159</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.satna.valueobjects.RegisterGroupC2CMessageServiceVO>";
        }
        #endregion
    }
}


