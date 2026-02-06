using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static InputTest OutFlowValidDataSuccess
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        public static InputTest OutFlowInvalidDataFailed
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = BuildInvalidDataResponse()
                };
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.DeadCustomerInformationVO>
    <firstName>{RandomGenerator.StringMaker.Get()}</firstName>
    <lastName>{RandomGenerator.StringMaker.Get()}</lastName>
    <fatherName>{RandomGenerator.StringMaker.Get()}</fatherName>
    <deathDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</deathDate>
    <nationalCode>{RandomGenerator.StringMaker.Get()}</nationalCode>
    <deadCustomerDepositInfoList>
        <com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositsVO>
            <depositNumber>{RandomGenerator.StringMaker.Get()}</depositNumber>
            <iban>{RandomGenerator.StringMaker.Get()}</iban>
            <depositType>{RandomGenerator.StringMaker.Get()}</depositType>
            <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
            <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
            <deadCustomerDepositTransactionsInfoVOS>
                <com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositTransactionsInfoVO>
                    <remainingTransaction>{RandomGenerator.IntegerMaker.Get()}</remainingTransaction>
                    <transactionAmount>{RandomGenerator.IntegerMaker.Get()}</transactionAmount>
                    <transactionDate>{RandomGenerator.StringMaker.GetPerisanDateTimeNow("yyyy/MM/dd")}</transactionDate>
                    <transactionTime>{RandomGenerator.StringMaker.GetPerisanDateTime("hh:mm.ss.ffffff")}</transactionTime>
                    <transactionAmontType>{RandomGenerator.StringMaker.Get()}</transactionAmontType>
                    <sideNationalCode></sideNationalCode>
                    <rsCode>-1</rsCode>
                    <transactionCode>-1</transactionCode>
                    <otherValues>
                        <entry>
                            <string>sideImd</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>terminalNumber</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>acquirerImd</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>pursuitNumber</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>initDocumentNumber</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>bankName</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>sideName</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                            <string>10.40.345.987</string>
                        </entry>
                        <entry>
                            <string>transactionSideSrcDepositNum</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>rrn</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>acquireCode</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>gateType</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                        <entry>
                            <string>gateSequence</string>
                            <string>{RandomGenerator.StringMaker.Get()}</string>
                        </entry>
                    </otherValues>
                    <errorMessage></errorMessage>
                    <responseTimeMillis>0</responseTimeMillis>
                    <requestId></requestId>
                </com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositTransactionsInfoVO>
            </deadCustomerDepositTransactionsInfoVOS>
        </com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositsVO>
        <com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositsVO>
            <depositNumber>{RandomGenerator.StringMaker.Get()}</depositNumber>
            <iban>{RandomGenerator.StringMaker.Get()}</iban>
            <depositType>{RandomGenerator.StringMaker.Get()}</depositType>
            <currentAmount>{RandomGenerator.IntegerMaker.Get()}</currentAmount>
            <currentWithdrawableAmount>{RandomGenerator.IntegerMaker.Get()}</currentWithdrawableAmount>
            <deadCustomerDepositTransactionsInfoVOS/>
        </com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositsVO>
    </deadCustomerDepositInfoList>
    <rsCode>DE_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DeadCustomerInformationVO>";
        }

        private static string BuildInvalidDataResponse()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.DeadCustomerInformationVO>
  <rsCode>DE_459</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.DeadCustomerInformationVO>";
        }
        #endregion
    }
}
