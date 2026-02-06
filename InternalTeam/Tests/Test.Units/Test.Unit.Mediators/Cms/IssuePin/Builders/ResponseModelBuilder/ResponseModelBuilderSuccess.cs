using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.IssuePin.Builders.ResponseModelBuilder
{
    internal class ResponseModelBuilderSuccess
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

        private string BuildValidModel()
        {
            return $@"<com.fanap.cms.service.valueobjects.request.IssuePinResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>{RandomGenerator.StringMaker.Get()}</message>
  <coreRSCode></coreRSCode>
  <cardPAN>{RandomGenerator.StringMaker.GetNumeric(16)}</cardPAN>
  <customerNumber>{RandomGenerator.StringMaker.GetNumeric(6)}</customerNumber>
  <cardHolderFullName>{RandomGenerator.StringMaker.Get()}</cardHolderFullName>
  <pin1>{RandomGenerator.StringMaker.Get()}</pin1>
  <requestDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</requestDate>
  <branchCode>{RandomGenerator.StringMaker.GetNumeric(3)}</branchCode>
  <authorityId>{RandomGenerator.StringMaker.GetNumeric(4)}</authorityId>
</com.fanap.cms.service.valueobjects.request.IssuePinResponseVO>";
        }
    }
}
