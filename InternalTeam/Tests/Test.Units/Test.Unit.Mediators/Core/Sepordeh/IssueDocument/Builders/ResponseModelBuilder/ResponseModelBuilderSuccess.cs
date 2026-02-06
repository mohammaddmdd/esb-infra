using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public static TheoryData<InputTest> OutFlowValidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToInt() },
                        requestBody: BuildValidModel()),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToInt() },
                        requestBody: BuildValidIsoModel()),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToInt() },
                        requestBody: BuildValidBillNumberModel()),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToInt() },
                        requestBody: BuildValidCashModel())

                };
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {
            return $@"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>{RandomGenerator.StringMaker.Get()}</depositNumber>
    <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
    <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
    <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
    <rsCode>DE_01</rsCode>
    <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>{RandomGenerator.StringMaker.Get()}</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
        }

        private static string BuildValidIsoModel()
        {
            return $@"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>{RandomGenerator.IntegerMaker.Get()}</depositNumber>
    <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
    <transactionAmount>{RandomGenerator.IntegerMaker.Get()}</transactionAmount>
    <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
    <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
    <debtor>true</debtor>
    <rsCode>DE_01</rsCode>
    <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>{RandomGenerator.StringMaker.Get()}</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>{RandomGenerator.IntegerMaker.Get()}</depositNumber>
    <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
    <transactionAmount>{RandomGenerator.IntegerMaker.Get()}</transactionAmount>
    <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
    <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
    <debtor>false</debtor>
    <rsCode>DE_01</rsCode>
    <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>{RandomGenerator.StringMaker.Get()}</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
        }

        private static string BuildValidBillNumberModel()
        {
            return $@"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>{RandomGenerator.IntegerMaker.Get()}</depositNumber>
    <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
    <transactionAmount>{RandomGenerator.IntegerMaker.Get()}</transactionAmount>
    <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
    <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
    <debtor>true</debtor>
    <rsCode>DE_01</rsCode>
    <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>{RandomGenerator.StringMaker.Get()}</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>{RandomGenerator.StringMaker.Get()}</depositNumber>
    <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
    <transactionAmount>{RandomGenerator.IntegerMaker.Get()}</transactionAmount>
    <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
    <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
    <debtor>false</debtor>
    <rsCode>DE_01</rsCode>
    <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>{RandomGenerator.StringMaker.Get()}</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
        }

        private static string BuildValidCashModel()
        {
            return $@"<list>
  <com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
    <depositNumber>{RandomGenerator.StringMaker.Get()}</depositNumber>
    <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
    <transactionAmount>{RandomGenerator.IntegerMaker.Get()}</transactionAmount>
    <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
    <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
    <debtor>true</debtor>
    <rsCode>DE_01</rsCode>
    <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
    <otherValues>
      <entry>
        <string>documentNumber</string>
        <string>{RandomGenerator.StringMaker.Get()}</string>
      </entry>
    </otherValues>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.sss")}</responseDateTime>
  </com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO>
</list>";
        }
        #endregion
    }
}
