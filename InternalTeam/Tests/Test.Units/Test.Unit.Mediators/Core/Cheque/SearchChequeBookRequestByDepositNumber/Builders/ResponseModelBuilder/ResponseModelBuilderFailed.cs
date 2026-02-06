using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber.Builders.ResponseModelBuilder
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
                        RequestBody = BuildEmtyResponse()
                    },
                     new InputTest()
                    {
                        RsCode = new[] {RsCodeResource.UnknownError.ToInt()},
                        RequestBody = BuildInvalidResponse()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildEmtyResponse()
        {
            return $@"<list/>";
        }
        private static string BuildInvalidResponse()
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
        #endregion
    }
}

