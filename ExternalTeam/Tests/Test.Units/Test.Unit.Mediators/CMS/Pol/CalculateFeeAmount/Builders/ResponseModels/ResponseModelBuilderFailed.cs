using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Builders.ResponseModels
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
                        RsCode = new[] { RsCodeResource.Amount_Not_Valid.ToInt() },
                        RequestBody = BuildInvalidValidAmountCode()
                    }
                };

                return theoryData;
            }
        }

        #region PrivateMethods

        private static string BuildInvalidValidAmountCode()
        {
            return $@"
                 <com.fanap.pol.valueobjects.service.response.transaction.PolCalculateFeeAmountResponseVO>
                  <rsCode>InvalidInputData</rsCode>
                  <inputData>Amount</inputData>
                  <message>{RandomGenerator.StringMaker.Get()}</message>
                  <coreRSCode></coreRSCode>
                </com.fanap.pol.valueobjects.service.response.transaction.PolCalculateFeeAmountResponseVO>";
        }

        #endregion
    }
}
