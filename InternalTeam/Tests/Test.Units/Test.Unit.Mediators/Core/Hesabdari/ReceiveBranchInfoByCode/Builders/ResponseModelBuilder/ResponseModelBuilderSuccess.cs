using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.management.valueobjects.ReceiveBranchInfoServiceResultVO>
  <receiveBranchInfoServiceVO>
    <branchCode>{RandomGenerator.IntegerMaker.Get()}</branchCode>
    <branchName>{RandomGenerator.StringMaker.Get()}</branchName>
    <address>{RandomGenerator.StringMaker.Get()}</address>
    <phoneNumber>{RandomGenerator.IntegerMaker.Get()}</phoneNumber>
    <fax>{RandomGenerator.IntegerMaker.Get()}</fax>
  </receiveBranchInfoServiceVO>
  <rsCode>MA_01</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.management.valueobjects.ReceiveBranchInfoServiceResultVO>";
             }
        #endregion
    }
}
