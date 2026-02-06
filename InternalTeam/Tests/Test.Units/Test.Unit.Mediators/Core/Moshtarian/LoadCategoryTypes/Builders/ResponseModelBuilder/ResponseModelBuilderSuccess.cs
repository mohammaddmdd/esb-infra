using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Moshtarian.LoadCategoryTypes.Builders.ResponseModelBuilder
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

            return $@"<com.fanap.business.customer.valueobjects.CustomerBasicInfoResultVO>
  <customerBasicInfoVOList>
      <com.fanap.business.customer.valueobjects.CustomerBasicInfoVO>
      <id>{RandomGenerator.IntegerMaker.Get()}</id>
      <name>{RandomGenerator.StringMaker.Get()}</name>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.customer.valueobjects.CustomerBasicInfoVO>
  </customerBasicInfoVOList>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.customer.valueobjects.CustomerBasicInfoResultVO>";
        }
       
        #endregion
    }
}
