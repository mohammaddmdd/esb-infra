using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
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

        public InputTest OutFlowInValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                    RequestBody = BuildInvalidModel()
                };
            }
        }

        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<list>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>{RandomGenerator.StringMaker.GetNumeric(2)}</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>{RandomGenerator.StringMaker.Get()}</chequeNumber>
    <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</chequeDate>
    <chequeAmount>{RandomGenerator.StringMaker.GetNumeric(5)}</chequeAmount>
    <chequeState>{RandomGenerator.StringMaker.Get()}</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</lastRequestStateDate>
    <totalCount>1</totalCount>
    <rsCode>CHQ_1</rsCode>
    <ischequestatedeleted>{RandomGenerator.BoolMaker.Get()}</ischequestatedeleted>
    <deletechequedepositreason>{RandomGenerator.StringMaker.Get()}</deletechequedepositreason>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
    <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>{RandomGenerator.StringMaker.GetNumeric(2)}</bankCode>
    <bankName>{RandomGenerator.StringMaker.Get()}</bankName>
    <chequeNumber>{RandomGenerator.StringMaker.Get()}</chequeNumber>
    <chequeDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</chequeDate>
    <chequeAmount>{RandomGenerator.StringMaker.GetNumeric(5)}</chequeAmount>
    <chequeState>{RandomGenerator.StringMaker.Get()}</chequeState>
    <lastRequestState>{RandomGenerator.StringMaker.Get()}</lastRequestState>
    <lastRequestStateDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</lastRequestStateDate>
    <totalCount>1</totalCount>
    <rsCode>CHQ_1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
    <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
</list>";
        }

        private string BuildInvalidModel()
        {
            return "<list/>";
        }
        #endregion
    }
}
