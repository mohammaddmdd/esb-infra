using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {
            return $@"<list>
<com.fanap.business.lc.valueobjects.ilccredit.AddSanctionVO>
<sanctionSerial>{RandomGenerator.StringMaker.Get()}</sanctionSerial>
<rsCode>ILC_0</rsCode>
<transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
 <otherValues/>
 <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
 <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
 <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
 </com.fanap.business.lc.valueobjects.ilccredit.AddSanctionVO></list>";
        }
        #endregion
    }
}
