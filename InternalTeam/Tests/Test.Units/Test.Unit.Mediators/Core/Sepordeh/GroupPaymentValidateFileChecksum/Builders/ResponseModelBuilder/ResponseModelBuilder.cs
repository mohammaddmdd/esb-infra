using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentValidateFileChecksum.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessResponseWhenFileNameIsInCorrect()),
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
        private static string BuildUnsuccessResponseWhenFileNameIsInCorrect()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentValidateFileChecksumVO>
<isValidChecksum>false</isValidChecksum>
  <rsCode>DE_448</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentValidateFileChecksumVO>";
        }

        private static string BuildSuccessResponse()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentValidateFileChecksumVO>
  <fileName>{RandomGenerator.StringMaker.Get()}</fileName>
  <isValidChecksum>{RandomGenerator.BoolMaker.Get()}</isValidChecksum>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentValidateFileChecksumVO>";
        }
       
        #endregion
    }
}
