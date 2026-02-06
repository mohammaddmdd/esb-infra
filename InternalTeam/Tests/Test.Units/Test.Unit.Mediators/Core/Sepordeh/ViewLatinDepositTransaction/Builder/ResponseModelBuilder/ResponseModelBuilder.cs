using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Sepordeh.ViewLatinDepositTransaction.Builder.ResponseModelBuilder
{
    public class ResponseModelBuilder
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


        public InputTest OutFlowFailedData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.InvalidDepositNumber.ToInt() },
                    RequestBody = BuildWithDe_06Failed()
                };
            }
        }



        private string BuildValidModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.LatinDepositTransactionInfoVO>
                  <bankName>pasargad</bankName>
                  <reportDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</reportDate>
                  <reportTime>{RandomGenerator.StringMaker.GetDateTimeNow("HH:mm:ss")}</reportTime>
                  <currencyName>{RandomGenerator.StringMaker.Get(3)}</currencyName>
                  <branchCode>{RandomGenerator.StringMaker.GetNumeric(2)}</branchCode>
                  <reportTitle>{RandomGenerator.StringMaker.Get()}</reportTitle>
                  <fromDate>{RandomGenerator.DateTimeMaker.GetMiladi().Date}</fromDate>
                  <toDate>{RandomGenerator.DateTimeMaker.GetMiladi().Date}</toDate>
                  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
                  <iban>{RandomGenerator.StringMaker.Get(26)}</iban>
                  <depositStatus>{RandomGenerator.StringMaker.Get()}</depositStatus>
                  <periodInitAmount>{RandomGenerator.StringMaker.GetNumeric(10)}</periodInitAmount>
                  <periodEndAmount>{RandomGenerator.StringMaker.GetNumeric(10)}</periodEndAmount>
                  <periodAvgAmount>{RandomGenerator.StringMaker.GetNumeric(10)}</periodAvgAmount>
                  <blockAmount>{RandomGenerator.StringMaker.GetNumeric(8)}</blockAmount>
                  <sumCreditor>{RandomGenerator.StringMaker.GetNumeric(3)}</sumCreditor>
                  <sumDebtor>{RandomGenerator.StringMaker.GetNumeric(8)}</sumDebtor>
                  <teller>{RandomGenerator.StringMaker.Get()}</teller>
                  <logs>
                    <com.fanap.business.deposit.service.valueobjects.LatinTransactionLogInfoVO>
                      <debtorAmount>{RandomGenerator.StringMaker.GetNumeric(10)}</debtorAmount>
                      <branchCode>{RandomGenerator.StringMaker.GetNumeric(10)}</branchCode>
                      <balance>{RandomGenerator.StringMaker.GetNumeric(10)}</balance>
                      <transactionAmount>{RandomGenerator.StringMaker.GetNumeric(10)}</transactionAmount>
                      <date>{RandomGenerator.DateTimeMaker.GetMiladi():dd/MM/yy}17/08/20</date>
                      <time>{RandomGenerator.StringMaker.GetNumeric(8)}</time>
                      <voucherNumber>{RandomGenerator.StringMaker.GetNumeric(10)}</voucherNumber>
                      <transferMoneyBillNumber>{RandomGenerator.StringMaker.GetNumeric(10)}</transferMoneyBillNumber>
                      <description>-</description>
                      <chequeNumbers>{RandomGenerator.StringMaker.GetNumeric(10)} </chequeNumbers>
                    </com.fanap.business.deposit.service.valueobjects.LatinTransactionLogInfoVO>
                  </logs>
                  <rsCode>DE_01</rsCode>
                  <transactionCode>{RandomGenerator.StringMaker.GetNumeric(1)}</transactionCode>
                  <otherValues/>
                  <errorMessage></errorMessage>
                  <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(4)}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss")}</responseDateTime>
                </com.fanap.business.deposit.service.valueobjects.LatinDepositTransactionInfoVO>";
        }

        private static string BuildWithDe_06Failed()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.LatinDepositTransactionInfoVO>
                          <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                          <rsCode>DE_06</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage defined-in=""com.fanap.business.deposit.valueobjects.GeneralVO""></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(4)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss")}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss")}</responseDateTime>
                        </com.fanap.business.deposit.service.valueobjects.LatinDepositTransactionInfoVO>";

        }
    }
}
