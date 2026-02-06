
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.CurrencyRateInMarketService.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.gl.valueobjects.CurrencyRateInMarketServiceResultVO>
  <exchangeRateMapListVO>
    <entry>
      <com.fanap.business.shared.valueobjects.CurrencyRateTableVO>
        <id>{RandomGenerator.IntegerMaker.Get()}</id>
        <name>{RandomGenerator.StringMaker.Get()}</name>
      </com.fanap.business.shared.valueobjects.CurrencyRateTableVO>
      <map>
        <entry>
          <long>{RandomGenerator.IntegerMaker.Get()}</long>
          <com.fanap.business.lc.valueobjects.ExchangeRateVO>
            <sellRate>{RandomGenerator.IntegerMaker.Get()}</sellRate>
            <oneYearDeposit>{RandomGenerator.IntegerMaker.Get()}</oneYearDeposit>
            <callMoneyDeposit>{RandomGenerator.IntegerMaker.Get()}</callMoneyDeposit>
            <oneDayDeposit>{RandomGenerator.IntegerMaker.Get()}</oneDayDeposit>
            <sixMonthDeposit>{RandomGenerator.IntegerMaker.Get()}</sixMonthDeposit>
            <nineMonthDeposit>{RandomGenerator.IntegerMaker.Get()}</nineMonthDeposit>
            <oneMonthDeposit>{RandomGenerator.IntegerMaker.Get()}</oneMonthDeposit>
            <threeMonthDeposit>{RandomGenerator.IntegerMaker.Get()}</threeMonthDeposit>
            <exchangeRate>{RandomGenerator.IntegerMaker.Get()}</exchangeRate>
            <oneWeekDeposit>{RandomGenerator.IntegerMaker.Get()}</oneWeekDeposit>
            <buyRate>{RandomGenerator.IntegerMaker.Get()}</buyRate>
            <currency>
              <centralBankCode>{RandomGenerator.StringMaker.Get()}</centralBankCode>
              <foreignName>{RandomGenerator.StringMaker.Get()}</foreignName>
              <globalCode>{RandomGenerator.IntegerMaker.Get()}</globalCode>
              <marketRate>{RandomGenerator.BoolMaker.Get()}</marketRate>
              <name>{RandomGenerator.StringMaker.Get()}</name>
              <reference>{RandomGenerator.BoolMaker.Get()}</reference>
              <exchangeRateChanges class=""org.hibernate.collection.internal.PersistentSet"">
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.gl.currencies.Currency.exchangeRateChanges</role>
                <key class=""long"">18618143231</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </exchangeRateChanges>
              <cashTypes class=""org.hibernate.collection.internal.PersistentList"">
                <initialized>false</initialized>
                <owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
                <cachedSize>-1</cachedSize>
                <role>com.fanap.domain.gl.currencies.Currency.cashTypes</role>
                <key class=""long"">18618143231</key>
                <dirty>false</dirty>
                <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
              </cashTypes>
              <swiftInfo>
                <isoCode>{RandomGenerator.StringMaker.Get()}</isoCode>
                <swiftCode>{RandomGenerator.StringMaker.Get()}</swiftCode>
                <currency reference=""../..""/>
                <id>{RandomGenerator.IntegerMaker.Get()}</id>
                <version>1</version>
              </swiftInfo>
              <referenceCurrency>
                <centralBankCode>1</centralBankCode>
                <foreignName>US Dollar</foreignName>
                <globalCode>18416796746</globalCode>
                <marketRate>false</marketRate>
                <name>دلار آمريکا</name>
                <reference>true</reference>
                <exchangeRateChanges class=""org.hibernate.collection.internal.PersistentSet"">
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.gl.currencies.Currency.exchangeRateChanges</role>
                  <key class=""long"">18416796746</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </exchangeRateChanges>
                <cashTypes class=""org.hibernate.collection.internal.PersistentList"">
                  <initialized>false</initialized>
                  <owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
                  <cachedSize>-1</cachedSize>
                  <role>com.fanap.domain.gl.currencies.Currency.cashTypes</role>
                  <key class=""long"">18416796746</key>
                  <dirty>false</dirty>
                  <allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
                </cashTypes>
                <swiftInfo>
                  <isoCode>840</isoCode>
                  <swiftCode>USD</swiftCode>
                  <currency reference=""../..""/>
                  <id>18416796745</id>
                  <version>1</version>
                </swiftInfo>
                <referenceCurrency reference=""..""/>
                <id>18416796746</id>
                <version>13</version>
                <enable>true</enable>
              </referenceCurrency>
              <id>18618143231</id>
              <version>3</version>
            </currency>
          </com.fanap.business.lc.valueobjects.ExchangeRateVO>
        </entry>     
      </map>
    </entry>
  </exchangeRateMapListVO>
  <rsCode>AC_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3242</responseTimeMillis>
  <requestDateTime>1401/04/06-15:40.21.897</requestDateTime>
  <responseDateTime>1401/04/06-15:40.25.139</responseDateTime>
</com.fanap.business.gl.valueobjects.CurrencyRateInMarketServiceResultVO>";
            
        }

    }


}
