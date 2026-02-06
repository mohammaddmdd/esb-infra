using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.report.valueobjects.directdebit.RegisterDDCOServiceVO>
  <endToEndId>{RandomGenerator.StringMaker.Get()}</endToEndId>
  <creditorName>{RandomGenerator.StringMaker.Get()}</creditorName>
  <creditorBank>{RandomGenerator.StringMaker.Get()}</creditorBank>
  <creditorId>{RandomGenerator.StringMaker.Get()}</creditorId>
  <creditorIban>{RandomGenerator.StringMaker.Get()}</creditorIban>
  <creditorBranchId>{RandomGenerator.IntegerMaker.Get()}</creditorBranchId>
  <debtorBank>{RandomGenerator.StringMaker.Get()}</debtorBank>
  <debtorName>{RandomGenerator.StringMaker.Get()}</debtorName>
  <debtorId>{RandomGenerator.StringMaker.Get()}</debtorId>
  <debtorIban>{RandomGenerator.StringMaker.Get()}</debtorIban>
  <debtorBranchId>{RandomGenerator.IntegerMaker.Get()}</debtorBranchId>
  <amount>{RandomGenerator.IntegerMaker.Get()}</amount>
  <requestCollectionDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</requestCollectionDate>
  <transferMoneyBillNumber>{RandomGenerator.IntegerMaker.Get()}</transferMoneyBillNumber>
  <Currency>{RandomGenerator.StringMaker.Get()}</Currency>
  <preNotificationDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</preNotificationDate>
  <preNotificationId>{RandomGenerator.IntegerMaker.Get()}</preNotificationId>
  <purposeCode>{RandomGenerator.StringMaker.Get()}</purposeCode>
  <referredDocNumber>{RandomGenerator.StringMaker.Get()}</referredDocNumber>
  <additionalInformation>{RandomGenerator.StringMaker.Get()}</additionalInformation>
  <state>{RandomGenerator.StringMaker.Get()}</state>
  <mandateRequestId>{RandomGenerator.StringMaker.Get()}</mandateRequestId>
  <maxAmount>{RandomGenerator.IntegerMaker.Get()}</maxAmount>
  <fromDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</fromDate>
  <toDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</toDate>
  <rsCode>DD_01</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.RegisterDDCOServiceVO>";
        }
        #endregion
    }
}
