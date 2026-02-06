using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.SearchGuaranteeFileWithCustomerNumber.Builders.ResponseModelBuilder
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
            return $@"<ir.dotin.guarantee.dto.GuaranteeFileDataListVO>
  <allMatchItemsNumber>{RandomGenerator.IntegerMaker.Get()}</allMatchItemsNumber>
  <guaranteeFileDataVOList>
    <ir.dotin.guarantee.dto.GuaranteeFileDataVo>
      <guaranteeFileAmount>{RandomGenerator.IntegerMaker.Get()}</guaranteeFileAmount>
      <currency>{RandomGenerator.StringMaker.Get()}</currency>
      <status>{RandomGenerator.StringMaker.Get()}</status>
      <guaranteeFileCode>{RandomGenerator.StringMaker.Get()}</guaranteeFileCode>
      <guaranteePracticalType>{RandomGenerator.StringMaker.Get()}</guaranteePracticalType>
    </ir.dotin.guarantee.dto.GuaranteeFileDataVo>
    <ir.dotin.guarantee.dto.GuaranteeFileDataVo>
      <issueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</issueDate>
      <expireDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</expireDate>
      <guaranteeFileAmount>{RandomGenerator.IntegerMaker.Get()}</guaranteeFileAmount>
      <currency>{RandomGenerator.StringMaker.Get()}</currency>
      <status>{RandomGenerator.StringMaker.Get()}</status>
      <guaranteeFileCode>{RandomGenerator.StringMaker.Get()}</guaranteeFileCode>
      <guaranteePracticalType>{RandomGenerator.StringMaker.Get()}</guaranteePracticalType>
    </ir.dotin.guarantee.dto.GuaranteeFileDataVo>
  </guaranteeFileDataVOList>
  <rsCode>GF_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</ir.dotin.guarantee.dto.GuaranteeFileDataListVO>";
        }
        #endregion
    }
}
