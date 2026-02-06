using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                   InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessResponse())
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
        private static string BuildUnsuccessResponse()
        {
            return $@"<com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>
  <rsCode>GF_02</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>";
        }
        private static string BuildSuccessResponse()
        {
            return $@"<com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>
  <guaranteeTypeCode>{RandomGenerator.IntegerMaker.Get()}</guaranteeTypeCode>
  <guaranteeTypeName>{RandomGenerator.StringMaker.Get()}</guaranteeTypeName>
  <guaranteeCode>{RandomGenerator.StringMaker.Get()}</guaranteeCode>
  <cost>{RandomGenerator.IntegerMaker.Get()}</cost>
  <cashAmount>{RandomGenerator.IntegerMaker.Get()}</cashAmount>
  <issueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</issueDate>
  <expireDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</expireDate>
  <stakeHolder>{RandomGenerator.StringMaker.Get()}</stakeHolder>
  <description>{RandomGenerator.StringMaker.Get()}</description>
  <branchCode>{RandomGenerator.IntegerMaker.Get()}</branchCode>
  <branchName>{RandomGenerator.StringMaker.Get()}</branchName>
  <guaranteeStatusValue>{RandomGenerator.StringMaker.Get()}</guaranteeStatusValue>
  <guaranteeStatusCode>{RandomGenerator.StringMaker.Get()}</guaranteeStatusCode>
  <guaranteeFileStepValue>{RandomGenerator.StringMaker.Get()}</guaranteeFileStepValue>
  <guaranteeFileStepCode>{RandomGenerator.StringMaker.Get()}</guaranteeFileStepCode>
  <guaranteeCurrencyName>{RandomGenerator.StringMaker.Get()}</guaranteeCurrencyName>
  <guaranteeCurrencyCode>IRR</guaranteeCurrencyCode>
  <centralBankCode>{RandomGenerator.IntegerMaker.Get()}</centralBankCode>
  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
  <customerAddress>{RandomGenerator.StringMaker.Get()}</customerAddress>
  <rsCode>GF_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO>";
        }

        #endregion
    }
}
