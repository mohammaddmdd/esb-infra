using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
  <achDetailsVOS>
    <com.fanap.business.ach.valueobjects.SearchAchDetailsVO>
      <endNew>{RandomGenerator.StringMaker.Get()}</endNew>
      <transactionNumber>{RandomGenerator.StringMaker.Get()}</transactionNumber>
      <documentNumber>{RandomGenerator.StringMaker.Get()}</documentNumber>
      <execDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</execDate>
      <amount>{RandomGenerator.IntegerMaker.Get()}</amount>
      <accsheb>{RandomGenerator.StringMaker.Get()}</accsheb>
      <bank>{RandomGenerator.StringMaker.Get()}</bank>
      <branch>{RandomGenerator.IntegerMaker.Get()}</branch>
      <state>{RandomGenerator.StringMaker.Get()}</state>
      <newFormatState>{RandomGenerator.StringMaker.Get()}</newFormatState>
      <srcComment>{RandomGenerator.StringMaker.Get()}</srcComment>
      <datetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</datetime>
      <acc>{RandomGenerator.StringMaker.Get()}</acc>
      <sheb>{RandomGenerator.StringMaker.Get()}</sheb>
      <accname>{RandomGenerator.StringMaker.Get()}</accname>
      <branchId>{RandomGenerator.IntegerMaker.Get()}</branchId>
      <destBankCode>{RandomGenerator.IntegerMaker.Get()}</destBankCode>
      <destBankName>{RandomGenerator.StringMaker.Get()}</destBankName>
      <transactionId>{RandomGenerator.StringMaker.Get()}</transactionId>
    </com.fanap.business.ach.valueobjects.SearchAchDetailsVO>
  </achDetailsVOS>
  <rsCode>ACH_01</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }
        #endregion
    }
}
