using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Hesabdari.GetHolidayService.Builders.ResponseModelBuilder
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
                    RequestBody = BuildInvalidDataResponse()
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
                    RequestBody = BuildValidModel()
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidDataResponse()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>EXCEPTION</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildValidModel()
        {
            return $@"<com.fanap.business.management.valueobjects.HolidayServiceResultVO>
  <holidayServiceVO>
    <isHoliday>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</isHoliday>
  </holidayServiceVO>
  <rsCode>MA_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.management.valueobjects.HolidayServiceResultVO>";
        }
        #endregion
    }
}
