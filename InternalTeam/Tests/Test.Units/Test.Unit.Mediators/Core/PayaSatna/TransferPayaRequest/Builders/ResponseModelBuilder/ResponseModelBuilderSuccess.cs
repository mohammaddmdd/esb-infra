using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Builders.ResponseModelBuilder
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
      <id>{RandomGenerator.IntegerMaker.Get(0,1000)}</id>
      <transferMoneyBillNumber></transferMoneyBillNumber>
      <endToEndId>{RandomGenerator.IntegerMaker.Get(0, 1000)}</endToEndId>
      <registerDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</registerDate>
      <address>{RandomGenerator.StringMaker.Get()}</address>
      <customerNumber>{RandomGenerator.IntegerMaker.Get()}</customerNumber>
      <postalCode>{RandomGenerator.StringMaker.Get()}</postalCode>
      <mobileNumber>{RandomGenerator.IntegerMaker.Get(0, 1000)}</mobileNumber>
      <destinationIBAN>{RandomGenerator.StringMaker.Get()}</destinationIBAN>
      <transferDescription>{RandomGenerator.StringMaker.Get()}</transferDescription>
      <nationalCode>{RandomGenerator.StringMaker.Get()}</nationalCode>
      <registrantBranchCode>{RandomGenerator.IntegerMaker.Get()}</registrantBranchCode>
      <dueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</dueDate>
      <dueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</dueDate>
      <amount>{RandomGenerator.IntegerMaker.Get()}</amount>
      <sourceDepositNumber>{RandomGenerator.StringMaker.Get()}</sourceDepositNumber>
      <senderReturnDepositNumber>{RandomGenerator.StringMaker.Get()}</senderReturnDepositNumber>
      <registerTime>{RandomGenerator.StringMaker.Get()}</registerTime>
      <receiverFullName>{RandomGenerator.StringMaker.Get()}</receiverFullName>
      <fullName>{RandomGenerator.StringMaker.Get()}</fullName>
      <phoneNumber>{RandomGenerator.StringMaker.Get()}</phoneNumber>
      <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
      <destinationBankCode>{RandomGenerator.IntegerMaker.Get()}</destinationBankCode>
      <destinationBankName>{RandomGenerator.StringMaker.Get()}</destinationBankName>
      <detailType>{RandomGenerator.StringMaker.Get()}</detailType>
      <state>{RandomGenerator.StringMaker.Get()}</state>
      <shahabCode>{RandomGenerator.StringMaker.Get()}</shahabCode>
      <nationality>{RandomGenerator.StringMaker.Get()}</nationality>
      <isGroupCT>{RandomGenerator.BoolMaker.Get()}</isGroupCT>
      <asyncTrackerId>{RandomGenerator.GenerateTransactionIdFourParts(string.Empty)}</asyncTrackerId>
      <rsCode>{RandomGenerator.IntegerMaker.Get()}</rsCode>
      <transactionCode>{RandomGenerator.GenerateTransactionIdFourParts(string.Empty)}</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
  </cts>
  <rsCode>ACH_01</rsCode>
  <transactionCode>{RandomGenerator.GenerateTransactionIdFourParts(string.Empty)}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get(0, 1000)}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
        }
        #endregion
    }
}