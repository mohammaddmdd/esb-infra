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
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidData()
                    }
                };
                return theoryData;
            }
        }

        public static string BuildInvalidData()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>GF_07</rsCode>
                      <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                      <otherValues/>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}

