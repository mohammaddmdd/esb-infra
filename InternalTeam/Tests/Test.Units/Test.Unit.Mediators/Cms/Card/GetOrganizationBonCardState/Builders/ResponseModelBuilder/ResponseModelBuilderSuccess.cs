using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.Card.GetOrganizationBonCardState.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.cms.service.valueobjects.OrganizationBonCard>
                  <rsCode>Success</rsCode>
                  <inputData>General</inputData>
                  <message>عمليات با موفقيت انجام شد</message>
                  <coreRSCode></coreRSCode>
                  <cardPAN>{RandomGenerator.LongMaker.Get()}</cardPAN>
                  <cardHolderFullName>{RandomGenerator.StringMaker.Get()}</cardHolderFullName>
                  <cardHolderPersonnelNo>{RandomGenerator.IntegerMaker.Get()}</cardHolderPersonnelNo>
                  <issueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</issueDate>
                  <cardState>{RandomGenerator.IntegerMaker.Get()}</cardState>
                </com.fanap.cms.service.valueobjects.OrganizationBonCard>";
                        }
        #endregion
    }
}
