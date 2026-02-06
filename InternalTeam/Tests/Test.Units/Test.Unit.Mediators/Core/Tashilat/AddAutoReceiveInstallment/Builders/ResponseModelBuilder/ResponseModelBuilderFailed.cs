using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.AddAutoReceiveInstallment.Builders.ResponseModelBuilder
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
                        requestBody: BuildInvalidModelWithDifferentDepostNumber(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModelWithFileNumber(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModelWithDepositNumbers(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModelWhenAutoReceiveInstallmentDefinedBefore(),
                        extraData: null)
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidModelWithDifferentDepostNumber()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.AutomaticInstallmentVO>
  <rsCode>LO_1905</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.uivo.file.AutomaticInstallmentVO>";
        }

        private static string BuildInvalidModelWithFileNumber()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.AutomaticInstallmentVO>
  <rsCode>LO_517</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.uivo.file.AutomaticInstallmentVO>";
        }
        private static string BuildInvalidModelWithDepositNumbers()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.AutomaticInstallmentVO>
  <rsCode>LO_39</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.uivo.file.AutomaticInstallmentVO>";
        }

        private static string BuildInvalidModelWhenAutoReceiveInstallmentDefinedBefore()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>LO_98</rsCode>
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
