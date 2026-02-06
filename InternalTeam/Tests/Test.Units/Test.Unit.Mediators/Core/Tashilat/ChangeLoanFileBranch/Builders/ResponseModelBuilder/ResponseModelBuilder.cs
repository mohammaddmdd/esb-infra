using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public InputTest ValidData
        {
            get
            {
                return InputTest.Set(
                    rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                    requestBody: BuildValidModel(),
                    extraData: null);
            }
        }

        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidGeneralVOModel(),
                        extraData: null),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidChangeLoanFileBranchVOModel(),
                        extraData: null)
                };
            }
        }

        #region PrivateMethods

        private string BuildValidModel()
        {
            return $@"<list>
  <com.fanap.business.loan.valueobjects.ChangeLoanFileBranchVO>
    <fileNumber>{RandomGenerator.StringMaker.Get()}</fileNumber>
    <rsCode>LO_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
  </com.fanap.business.loan.valueobjects.ChangeLoanFileBranchVO>
</list>";
        }

        private static string BuildInvalidGeneralVOModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>LO_1919</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildInvalidChangeLoanFileBranchVOModel()
        {
            return $@"<list>
  <com.fanap.business.loan.valueobjects.ChangeLoanFileBranchVO>
    <rsCode>LO_331</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
  </com.fanap.business.loan.valueobjects.ChangeLoanFileBranchVO>
</list>";
        }

        #endregion
    }
}
