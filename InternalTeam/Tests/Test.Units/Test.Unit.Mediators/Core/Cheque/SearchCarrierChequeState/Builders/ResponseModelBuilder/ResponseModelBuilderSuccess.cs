using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public static TheoryData<InputTest> OutFlowValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                        RequestBody = BuildValidModel()
                    },
                        new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                        RequestBody = BuildValidModelWithCheque()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildValidModel()
        {
            return $@"<list>
 <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
 <bankCode>57</bankCode>
 <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
 <chequeNumber>1400/20106</chequeNumber>
 <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</chequeDate>
 <chequeAmount>9000</chequeAmount>
 <chequeState>{RandomGenerator.StringMaker.Get()}</chequeState>
 <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
 <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</lastRequestStateDate>
 <totalCount>94</totalCount>
 <rsCode>CHQ_1</rsCode>
 <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
 <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
 <transactionCode>-1</transactionCode>
 <otherValues/>
   <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
 </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
</list>";
        }
        private static string BuildValidModelWithCheque()
        {
            return $@"<list>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>57</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>162/11013</chequeNumber>
    <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</chequeDate>
    <chequeAmount>1</chequeAmount>
    <chequeState>CS_03</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</lastRequestStateDate>
    <totalCount>6</totalCount>
    <rsCode>CHQ_1</rsCode>
    <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
    <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
     <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>57</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>162/11018</chequeNumber>
    <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</chequeDate>
    <chequeAmount>1</chequeAmount>
    <chequeState>CS_07</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</lastRequestStateDate>
    <totalCount>6</totalCount>
    <rsCode>CHQ_1</rsCode>
    <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
    <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
    <transactionCode>-1</transactionCode>
    <otherValues/>
      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>57</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>901/16</chequeNumber>
    <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</chequeDate>
    <chequeAmount>12345</chequeAmount>
    <chequeState>CS_07</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</lastRequestStateDate>
    <totalCount>6</totalCount>
    <rsCode>CHQ_1</rsCode>
    <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
    <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
    <transactionCode>-1</transactionCode>
    <otherValues/>
     <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>57</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>901/16</chequeNumber>
    <chequeDate>1401/02/04</chequeDate>
    <chequeAmount>12345</chequeAmount>
    <chequeState>CS_07</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>1401/02/03</lastRequestStateDate>
    <totalCount>6</totalCount>
    <rsCode>CHQ_1</rsCode>
    <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
    <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>010</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>0/46247072</chequeNumber>
    <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</chequeDate>
    <chequeAmount>90000</chequeAmount>
    <chequeState>CS_00</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</lastRequestStateDate>
    <totalCount>6</totalCount>
    <rsCode>CHQ_1</rsCode>
    <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
    <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>010</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>1400/143110</chequeNumber>
    <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</chequeDate>
    <chequeAmount>9000000000000</chequeAmount>
    <chequeState>CS_00</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</lastRequestStateDate>
    <totalCount>6</totalCount>
    <rsCode>CHQ_1</rsCode>
    <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
    <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
</list>";
        }
        #endregion
    }
}