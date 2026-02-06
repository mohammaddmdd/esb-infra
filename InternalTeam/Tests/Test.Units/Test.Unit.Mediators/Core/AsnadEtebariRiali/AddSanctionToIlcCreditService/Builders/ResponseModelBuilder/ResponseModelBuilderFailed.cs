using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Builders.ResponseModelBuilder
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
                        RequestBody = BuildInvalidSanction()
                    } ,
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidAmount()
                    } ,
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildInvalidSanction()
        {
            return $@"<list>
<com.fanap.business.lc.valueobjects.ilccredit.AddSanctionVO>
<sanctionSerial>{RandomGenerator.StringMaker.Get()}</sanctionSerial>
<rsCode>I0</rsCode>
<transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
 <otherValues/>
 <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
 <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
 <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
 </com.fanap.business.lc.valueobjects.ilccredit.AddSanctionVO></list>";

        }

        private static string BuildInvalidAmount()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rscode>ILC_150</rscode>
  <transactioncode>{RandomGenerator.IntegerMaker.Get()}</transactioncode>
  <othervalues>
  <errormessage>{RandomGenerator.StringMaker.Get()}</errormessage>
  <responsetimemillis>{RandomGenerator.IntegerMaker.Get()}</responsetimemillis>
  <requestdatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestdatetime>
  <responsedatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responsedatetime>
</othervalues></com.fanap.business.deposit.valueobjects.GeneralVO>";

        }
        #endregion
    }
}
