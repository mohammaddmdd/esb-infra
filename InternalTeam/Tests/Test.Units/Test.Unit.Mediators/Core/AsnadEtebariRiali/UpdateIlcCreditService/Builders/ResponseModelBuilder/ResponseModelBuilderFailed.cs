using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.UpdateIlcCreditService.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvaliResponse()
                    }
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildInvaliResponse()
        {
            return $@"<list>
<com.fanap.business.lc.valueobjects.ilccredit.updateilccreditvo>
<rsCode>ILC_164</rsCode>
<transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
 <otherValues/>
 <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
 <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
 <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
 </com.fanap.business.lc.valueobjects.ilccredit.updateilccreditvo></list>";

        }
        #endregion
    }
}
