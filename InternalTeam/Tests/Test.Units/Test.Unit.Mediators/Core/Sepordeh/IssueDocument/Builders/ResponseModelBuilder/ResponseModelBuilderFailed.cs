using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInvalidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToInt() },
                        requestBody: BuildInvalidModel()),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToInt() },
                        requestBody: BuildGeneralInvalidModel())
                };

            }
        }

        #region PrivateMethods
        private static string BuildInvalidModel()
        {
            return $@"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <rsCode>AC_115</rsCode>
    <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
        }

        private static string BuildGeneralInvalidModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DE_465</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        #endregion
    }
}
