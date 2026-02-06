using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.SumAmountPastAndCurrentLoanFile.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.BadNumber.ToSafeInt() },
                        requestBody: BuildInvalidModelWithInvalidCustomerNumber(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModel(),
                        extraData: null) 
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidModelWithInvalidCustomerNumber()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.file.SumAmountPastAndCurrentLoanFileVO>
                      <rsCode>LO_20</rsCode>
                      <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                      <otherValues/>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
                    </com.fanap.business.loan.valueobjects.uivo.file.file.SumAmountPastAndCurrentLoanFileVO>";
        }

        
        private static string BuildInvalidModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                  <rsCode>LO_1218</rsCode>
                  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                  <otherValues/>
                  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
                </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        #endregion
    }
}
