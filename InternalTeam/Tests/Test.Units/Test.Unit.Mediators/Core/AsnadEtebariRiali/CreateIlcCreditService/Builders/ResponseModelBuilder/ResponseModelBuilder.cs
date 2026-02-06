using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CreateIlcCreditService.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static InputTest InvalidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = BuildInvalidResponse()
                };
            }
        }

        public static InputTest ValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidResponse()
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidResponse()
        {
            return $@"<list>
  <com.fanap.business.lc.valueobjects.ilccredit.CreateIlcCreditVO>
    <rsCode>ILC_280</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
  </com.fanap.business.lc.valueobjects.ilccredit.CreateIlcCreditVO>
</list>";
        }

        private static string BuildValidResponse()
        {
            return $@"<list>
  <com.fanap.business.lc.valueobjects.ilccredit.CreateIlcCreditVO>
    <creditNumber>{RandomGenerator.StringMaker.Get()}</creditNumber>
    <rsCode>ILC_0</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
  </com.fanap.business.lc.valueobjects.ilccredit.CreateIlcCreditVO>
</list>";
        }
        #endregion
    }
}
