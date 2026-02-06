using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>CHQ_1</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues>
    <entry>
      <string>owner</string>
      <string>{RandomGenerator.StringMaker.Get()}</string>
    </entry>
    <entry>
      <string>dataToBeSigned</string>
      <string>{RandomGenerator.StringMaker.Get()}</string>
    </entry>
    <entry>
      <string>requestId</string>
      <string>{RandomGenerator.StringMaker.Get()}</string>
    </entry>
    <entry>
      <string>callbackURL</string>
      <string>{RandomGenerator.StringMaker.Get()}</string>
    </entry>
    <entry>
      <string>holder</string>
      <string>{RandomGenerator.StringMaker.Get()}</string>
    </entry>
    <entry>
      <string>certificateAlias</string>
      <string>{RandomGenerator.StringMaker.Get()}</string>
    </entry>
    <entry>
      <string>certificateProfileTypeId</string>
      <string>{RandomGenerator.StringMaker.Get()}</string>
    </entry>
  </otherValues>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        #endregion
    }
}
