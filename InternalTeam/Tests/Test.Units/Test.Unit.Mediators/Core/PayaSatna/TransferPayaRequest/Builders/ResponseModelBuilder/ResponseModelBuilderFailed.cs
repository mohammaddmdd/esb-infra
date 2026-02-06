using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Builders.ResponseModelBuilder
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
                        RsCode = new[] { RsCodeResource.InvalidTransferMoneyAmount.ToInt() },
                        RequestBody = BuildInvalidTransactionDate()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidTransactionDate()
        {
            return $@"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
  <rsCode>ACH_16</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
        }
        #endregion
    }
}