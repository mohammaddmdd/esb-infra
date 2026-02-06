using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Builders.ResponseModelBuilder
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
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModelRemoverCustomer(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModelWrongCustomer(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModeNotAliveCustomer(),
                        extraData: null)
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidModelRemoverCustomer()
        {
            return $@"<com.fanap.business.loan.valueobjects.ManageLoanFileGuarantorInfoVO>
  <fileNumber>{RandomGenerator.StringMaker.Get()}</fileNumber>
  <rsCode>LO_1903</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.ManageLoanFileGuarantorInfoVO>";
        }

        private static string BuildInvalidModeNotAliveCustomer()
        {
            return $@"<com.fanap.business.loan.valueobjects.ManageLoanFileGuarantorInfoVO>
  <fileNumber>{RandomGenerator.StringMaker.Get()}</fileNumber>
  <rsCode>LO_1902</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.ManageLoanFileGuarantorInfoVO>";
        }
        private static string BuildInvalidModelWrongCustomer()
        {
            return $@"<com.fanap.business.loan.valueobjects.ManageLoanFileGuarantorInfoVO>
  <fileNumber>{RandomGenerator.StringMaker.Get()}</fileNumber>
  <rsCode>LO_1286</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.ManageLoanFileGuarantorInfoVO>";
        }
        #endregion
    }
}