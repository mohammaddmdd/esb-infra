using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.GetOrganizationBonCards.Builders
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


        private string BuildValidModel()
        {
            return $@"
                    <com.fanap.cms.service.valueobjects.OrganizationBonCardsVO>
                      <rsCode>Success</rsCode>
                      <inputData>General</inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      <coreRSCode></coreRSCode>
                      <bonCards>
                        <com.fanap.cms.service.valueobjects.OrganizationBonCard>
                          <message>{RandomGenerator.StringMaker.Get()}</message>
                          <coreRSCode></coreRSCode>
                          <cardPAN>{RandomGenerator.IntegerMaker.Get(16,16)}</cardPAN>
                          <cardHolderFullName>{RandomGenerator.StringMaker.Get()}</cardHolderFullName>
                          <cardHolderPersonnelNo>{RandomGenerator.IntegerMaker.Get()}</cardHolderPersonnelNo>
                          <issueDate>1399/10/04</issueDate>
                          <cardState>{RandomGenerator.IntegerMaker.Get()}</cardState>
                          <openToBuy>{RandomGenerator.DecimalMaker.Get()}</openToBuy>
                        </com.fanap.cms.service.valueobjects.OrganizationBonCard>                      
                      </bonCards>
                      <organizationName>{RandomGenerator.StringMaker.Get()}</organizationName>
                      <organizationId>{RandomGenerator.IntegerMaker.Get()}</organizationId>
                    </com.fanap.cms.service.valueobjects.OrganizationBonCardsVO>";
        }
    }
}
