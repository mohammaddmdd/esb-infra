using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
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
        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
  <cts>
    <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
      <id>18834513190</id>
      <transferMoneyBillNumber>{RandomGenerator.StringMaker.Get()}</transferMoneyBillNumber>
      <endToEndId>{RandomGenerator.StringMaker.Get()}</endToEndId>
      <registerDate>{RandomGenerator.StringMaker.Get()}</registerDate>
      <manualId></manualId>
      <address>{RandomGenerator.StringMaker.Get()}</address>
      <customerNumber>{RandomGenerator.StringMaker.Get()}</customerNumber>
      <postalCode>{RandomGenerator.StringMaker.Get()}</postalCode>
      <mobileNumber>{RandomGenerator.StringMaker.Get()}</mobileNumber>
      <destinationIBAN>{RandomGenerator.StringMaker.Get()}</destinationIBAN>
      <transferDescription>{RandomGenerator.StringMaker.Get()}</transferDescription>
      <nationalCode>{RandomGenerator.StringMaker.Get()}</nationalCode>
      <registrantBranchCode>{RandomGenerator.StringMaker.Get()}</registrantBranchCode>
      <dueDate>{RandomGenerator.StringMaker.Get()}</dueDate>
      <amount>7</amount>
      <sourceDepositNumber>{RandomGenerator.StringMaker.Get()}</sourceDepositNumber>
      <senderReturnDepositNumber>{RandomGenerator.StringMaker.Get()}</senderReturnDepositNumber>
      <registerTime>{RandomGenerator.StringMaker.Get()}</registerTime>
      <receiverFullName>{RandomGenerator.StringMaker.Get()}</receiverFullName>
      <fullName>{RandomGenerator.StringMaker.Get()}</fullName>
      <phoneNumber>{RandomGenerator.StringMaker.Get()}</phoneNumber>
      <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
      <destinationBankCode>{RandomGenerator.StringMaker.Get()}</destinationBankCode>
      <destinationBankName>{RandomGenerator.StringMaker.Get()}</destinationBankName>
      <state>{RandomGenerator.StringMaker.Get()}</state>
      <commissionDepositNumber>{RandomGenerator.StringMaker.Get()}</commissionDepositNumber>
      <rsCode>{RandomGenerator.StringMaker.Get()}</rsCode>
      <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
  </cts>
  <rsCode>ACH_01</rsCode>
  <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
        }
        #endregion
    }
}
