using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequev2.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }
        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<com.fanap.business.cheque.dashboard.api.dto.SharedChequeDtoList>
  <cheques>
    <com.fanap.business.cheque.dashboard.api.dto.SharedChequeDto>
      <chequeNumber>{RandomGenerator.StringMaker.Get()}</chequeNumber>
      <ownerBank>
        <code>{RandomGenerator.IntegerMaker.Get()}</code>
        <name>{RandomGenerator.StringMaker.Get()}</name>
      </ownerBank>
      <ownerBranch/>
      <currency/>
      <chequeState>
        <code>{RandomGenerator.StringMaker.Get()}</code>
        <value>{RandomGenerator.StringMaker.Get()}</value>
      </chequeState>
      <chequeType>
        <code>{RandomGenerator.StringMaker.Get()}</code>
        <value>{RandomGenerator.StringMaker.Get()}</value>
      </chequeType>
      <chequeMediaType/>
      <isChequeBlocked>{RandomGenerator.BoolMaker.Get()}</isChequeBlocked>
      <isResolveNegativeEffect>{RandomGenerator.BoolMaker.Get()}</isResolveNegativeEffect>
    </com.fanap.business.cheque.dashboard.api.dto.SharedChequeDto>
  </cheques>
  <count>{RandomGenerator.IntegerMaker.Get()}</count>
  <rsCode>CHQ_1</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.cheque.dashboard.api.dto.SharedChequeDtoList>";
        }
        #endregion
    }
}