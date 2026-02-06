using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.Card.GetOrganizationBonCardState.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { Test.Unit.Shared.Resources.ThirdParty.Cms.InvalidInputData_CustomerNumber.ToInt() },
                        RequestBody = BuildInvalidCustomerNumber()
                    },
                     new InputTest()
                    {
                        RsCode = new[] { Test.Unit.Shared.Resources.ThirdParty.Cms.InvalidInputData_CardPAN.ToInt() },
                        RequestBody = BuildInvalidCardNumber()
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildIvalidOrganizationId()
                    }
                    //  ,
                    //  new InputTest()
                    //{
                    //    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    //    RequestBody = BuildBusinessException()
                    //}
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidCustomerNumber()
        {
            return $@"<com.fanap.cms.service.valueobjects.OrganizationBonCard>
                      <rsCode>InvalidInputData</rsCode>
                      <inputData>CustomerNumber</inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      <coreRSCode></coreRSCode>
                    </com.fanap.cms.service.valueobjects.OrganizationBonCard>";
        }
        private static string BuildInvalidCardNumber()
        {
            return $@"<com.fanap.cms.service.valueobjects.OrganizationBonCard>
                      <rsCode>InvalidInputData</rsCode>
                      <inputData>CardPAN</inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      <coreRSCode></coreRSCode>
                    </com.fanap.cms.service.valueobjects.OrganizationBonCard>";
        }
        private static string BuildIvalidOrganizationId()
        {
            return $@"<com.fanap.cms.service.valueobjects.OrganizationBonCard>
                      <rsCode>InvalidInputData</rsCode>
                      <inputData>OrganizationId</inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      <coreRSCode></coreRSCode>
                    </com.fanap.cms.service.valueobjects.OrganizationBonCard>";
        }

        //private static string BuildBusinessException()
        //{
        //    return $@"<com.fanap.cms.service.valueobjects.OrganizationBonCard>
        //              <rsCode>BusinessException</rsCode>
        //              <inputData>General</inputData>
        //              <message>{RandomGenerator.StringMaker.Get()}</message>
        //              <coreRSCode></coreRSCode>
        //            </com.fanap.cms.service.valueobjects.OrganizationBonCard>";
        //}

        #endregion
    }
}

