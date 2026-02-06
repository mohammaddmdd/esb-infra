using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.SumAmountPastAndCurrentLoanFile.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return InputTest.Set(
                    rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                    requestBody: BuildValidModel(),
                    extraData: null);
            }
        }

        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.file.SumAmountPastAndCurrentLoanFileVO>
              <sumAmountPastLoanFile>{RandomGenerator.StringMaker.GetNumeric(10)}</sumAmountPastLoanFile>
              <sumAmountCurrentLoanFile>{RandomGenerator.StringMaker.GetNumeric(10)}</sumAmountCurrentLoanFile>
              <rsCode>LO_01</rsCode>
              <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
              <otherValues/>
              <errorMessage></errorMessage>
              <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
              <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
              <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
            </com.fanap.business.loan.valueobjects.uivo.file.file.SumAmountPastAndCurrentLoanFileVO>";
        }
        #endregion
    }
}
