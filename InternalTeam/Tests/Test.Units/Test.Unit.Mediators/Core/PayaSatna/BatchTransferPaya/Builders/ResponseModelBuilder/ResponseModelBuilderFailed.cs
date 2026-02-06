using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Builders.ResponseModelBuilder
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
                        RequestBody = BuildInvalidTransferMoneyBillNumber()
                    }
                     ,
                     new InputTest()
                    {
                        RsCode = new[] {RsCodeResource.UnknownError.ToInt()},
                        RequestBody = BuildInvalidDateInResponse()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidTransferMoneyBillNumber()
        {
            return $@"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
  <rsCode>DE_28</rsCode>
  <transactionCode></transactionCode>
  <otherValues>
    <entry>
      <string>documentNumber</string>
      <string></string>
    </entry>
  </otherValues>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
        }
        private static string BuildInvalidDateInResponse()
        {
            return $@"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
 <rsCode>ACH_98</rsCode>
  <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";

        }
        #endregion
    }
}

