using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public static TheoryData<InputTest> OutFlowValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                        RequestBody = BuildValidData()
                    }
                };
                return theoryData;
            }
        }
        private static string BuildValidData()
        {
            return $@"<com.fanap.business.deposit.valueobjects.CustomerDepositInfoListVO>
  <customerDepositsInfoDTO>
    <customerNumber>{RandomGenerator.IntegerMaker.Get()}</customerNumber>
    <realCustomer>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</realCustomer>
    <depositInfo>
      <com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoDTO>
        <depositNumber>{RandomGenerator.StringMaker.Get()}</depositNumber>
        <depositTitle>{RandomGenerator.StringMaker.Get()}</depositTitle>
        <depositTypeTitle>{RandomGenerator.StringMaker.Get()}</depositTypeTitle>
        <iban>{RandomGenerator.StringMaker.Get()}</iban>
        <depositCurrencyDataInfoVO>
          <com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO>
            <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
            <swiftCode>{RandomGenerator.StringMaker.Get()}</swiftCode>
            <state>{RandomGenerator.StringMaker.Get()}</state>
            <withdrawAmount>{RandomGenerator.IntegerMaker.Get()}</withdrawAmount>
            <withdrawRight>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</withdrawRight>
            <depositRight>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</depositRight>
          </com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO>
        </depositCurrencyDataInfoVO>
      </com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoDTO>
      <com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoDTO>
        <depositNumber>1.10.10020.1</depositNumber>
        <depositTitle>{RandomGenerator.StringMaker.Get()}</depositTitle>
        <depositTypeTitle>{RandomGenerator.StringMaker.Get()}-</depositTypeTitle>
        <iban>{RandomGenerator.StringMaker.Get()}</iban>
        <depositCurrencyDataInfoVO>
          <com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO>
            <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
            <swiftCode>{RandomGenerator.StringMaker.Get()}</swiftCode>
            <state>{RandomGenerator.StringMaker.Get()}</state>
            <withdrawAmount>{RandomGenerator.StringMaker.Get()}</withdrawAmount>
            <withdrawRight>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</withdrawRight>
            <depositRight>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</depositRight>
          </com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO>
        </depositCurrencyDataInfoVO>
      </com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoDTO>
    </depositInfo>
  </customerDepositsInfoDTO>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.CustomerDepositInfoListVO>
";
        }
    }
}