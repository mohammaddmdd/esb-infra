using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return InputTest.Set(
                    rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                    requestBody: BuildValidModel(),
                    extraData: null);
            }
        }

        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
  <number>{RandomGenerator.StringMaker.Get()}</number>
  <title>{RandomGenerator.StringMaker.Get()}</title>
  <installmentCount>{RandomGenerator.StringMaker.Get()}</installmentCount>
  <debtAmount>{RandomGenerator.StringMaker.Get()}</debtAmount>
  <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
  <currencySwiftCode>{RandomGenerator.StringMaker.Get()}</currencySwiftCode>
  <fileState>{RandomGenerator.StringMaker.Get()}</fileState>
  <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
  <remainingMainAmount>{RandomGenerator.StringMaker.Get()}</remainingMainAmount>
  <customerNumber>{RandomGenerator.StringMaker.Get()}</customerNumber>
  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
  <rsCode>LO_01</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        #endregion
    }
}
