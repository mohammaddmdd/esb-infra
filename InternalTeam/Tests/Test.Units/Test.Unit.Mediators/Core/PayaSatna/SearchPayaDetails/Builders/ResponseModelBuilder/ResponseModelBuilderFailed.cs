using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                        RequestBody = BuildEmptyResponse()
                    },
                     new InputTest()
                    {
                        RsCode = new[] {RsCodeResource.InvalidIBANNumber.ToInt()},
                        RequestBody = BuildInvalidSourceDepositNumberOrIban()
                    }
                     ,
                     new InputTest()
                    {
                        RsCode = new[] {RsCodeResource.UnknownError.ToInt()},
                        RequestBody = BuildInvalidMaxResult()
                    }
                     ,
                     new InputTest()
                    {
                        RsCode = new[] {RsCodeResource.UnknownError.ToInt()},
                        RequestBody = BuildInvalidFirstResult()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildEmptyResponse()
        {
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                      <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                      <otherValues/>
                      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                    </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }
        private static string BuildInvalidSourceDepositNumberOrIban()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>DE_44</rsCode>
                      <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                      <otherValues/>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

            }

        private static string BuildInvalidMaxResult()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>EXCEPTION</rsCode>
                      <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                      <otherValues/>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

        }

        private static string BuildInvalidFirstResult()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>GE_01</rsCode>
                      <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                      <otherValues/>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";

        }
        #endregion
    }
}

