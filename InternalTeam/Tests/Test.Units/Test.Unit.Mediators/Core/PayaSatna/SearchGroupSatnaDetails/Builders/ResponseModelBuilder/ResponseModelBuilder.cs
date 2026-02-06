using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static InputTest InvalidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                    RequestBody = BuildInvalidResponseRecordNotFound()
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
        private static string BuildInvalidResponseRecordNotFound()
        {
            return $@"<com.fanap.business.satna.valueobjects.C2CReturnVOs>
  <satnaAsyncGroupC2CServiceVO/>
  <count>0</count>
  <rsCode>SATNA_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.satna.valueobjects.C2CReturnVOs>";
        }

        private static string BuildValidResponse()
        {
            return $@"<com.fanap.business.satna.valueobjects.C2CReturnVOs>
  <satnaAsyncGroupC2CServiceVO>
    <com.fanap.business.satna.valueobjects.SearchAsyncGroupC2CServiceVO>
      <userReferenceNumber>{RandomGenerator.StringMaker.GetNumeric(20)}</userReferenceNumber>
      <cost>{RandomGenerator.StringMaker.GetNumeric(10)}</cost>
      <recieverDepositNumber>{RandomGenerator.StringMaker.Get()}</recieverDepositNumber>
      <statusValue>{RandomGenerator.StringMaker.Get()}</statusValue>
      <transactionId>{RandomGenerator.StringMaker.Get()}</transactionId>
      <isSuccess>true</isSuccess>
      <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
    </com.fanap.business.satna.valueobjects.SearchAsyncGroupC2CServiceVO>
  </satnaAsyncGroupC2CServiceVO>
  <count>1</count>
  <rsCode>SATNA_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.satna.valueobjects.C2CReturnVOs>";
        }
        #endregion
    }
}
