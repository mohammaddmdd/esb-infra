using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidBranchGroupCode()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildEmptyResponse()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                        RequestBody = BuildEmptyListModel()
                    }
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildInvalidBranchGroupCode()
        {
            return $@"
<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>LO_393</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildEmptyResponse()
        {
            return $@"<list>
 <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
    <installmentVOs/>
    <rsCode>LO_1774</rsCode>
    <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
  </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
</list>";
        }

        private static string BuildEmptyListModel()
        {
            return $@"<list></list>";
        }
        #endregion
    }
}