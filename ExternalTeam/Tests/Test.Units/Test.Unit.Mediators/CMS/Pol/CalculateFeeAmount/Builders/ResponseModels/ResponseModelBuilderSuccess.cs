using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Builders.ResponseModels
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
            return $@"
                    <com.fanap.pol.valueobjects.service.response.transaction.PolCalculateFeeAmountResponseVO>
                      <rsCode>Success</rsCode>
                      <inputData>General</inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      <coreRSCode></coreRSCode>
                      <feeAmount>{RandomGenerator.DoubleMaker.Get()}</feeAmount>
                    </com.fanap.pol.valueobjects.service.response.transaction.PolCalculateFeeAmountResponseVO>";
        }

        #endregion
    }
}
