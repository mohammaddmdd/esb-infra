using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.GetOrganizationBonCards.Builders
{
    public  class ResponseModelBuilderFailed : BaseRequestModelBuilder
    {

        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.InvalidCardStatus.ToInt() },
                    RequestBody = BuildInvalidModel("InvalidInputData", "CardState")
                };
            }
        }

        public static  TheoryData<InputTest> InvalidData
        {
            get
            {
                return new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.InvalidCardStatus.ToInt() },BuildInvalidModel("InvalidInputData", "CardState")),
                    InputTest.Set(new [] { RsCodeResource.CustomerNumberIsIncorrect.ToInt() },BuildInvalidModel("InvalidInputData", "CustomerNumber")),
                }; 
            }
        }


        private static string BuildInvalidModel(string rsCode, string InputData)
        {
            return $@"
                    <com.fanap.cms.service.valueobjects.OrganizationBonCardsVO>
                      <rsCode>{rsCode}</rsCode>
                      <inputData>{InputData}</inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      <coreRSCode></coreRSCode>
                    </com.fanap.cms.service.valueobjects.OrganizationBonCardsVO>";
        }

    }
}
