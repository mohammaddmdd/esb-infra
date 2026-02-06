using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.satna.valueobjects.RegisterGroupC2CMessageServiceVO>
<c2CReturnVOS>
<com.fanap.business.satna.valueobjects.C2CReturnVO>
<senderReturnDepositNumber>{RandomGenerator.StringMaker.Get()}</senderReturnDepositNumber>
<senderCustomerNumber>{RandomGenerator.StringMaker.Get()}</senderCustomerNumber>
<senderName>{RandomGenerator.StringMaker.Get()}</senderName>
<senderLastName>{RandomGenerator.StringMaker.Get()}</senderLastName>
<senderNationalCode>{RandomGenerator.StringMaker.Get()}</senderNationalCode>
<cost>{RandomGenerator.IntegerMaker.Get()}</cost>
<currency>
<centralBankCode>{RandomGenerator.IntegerMaker.Get()}</centralBankCode>
<foreignName>{RandomGenerator.StringMaker.Get()}</foreignName>
<globalCode>{RandomGenerator.IntegerMaker.Get()}</globalCode>
<marketRate>{RandomGenerator.BoolMaker.Get()}</marketRate>
<name>{RandomGenerator.StringMaker.Get()}</name>
<reference>{RandomGenerator.BoolMaker.Get()}</reference>
<exchangeRateChanges class=""org.hibernate.collection.internal.PersistentSet"">
<initialized>{RandomGenerator.BoolMaker.Get()}</initialized>
<owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
<cachedSize>{RandomGenerator.IntegerMaker.Get()}</cachedSize>
<role>com.fanap.domain.gl.currencies.Currency.exchangeRateChanges</role>
<key class=""long"">{RandomGenerator.IntegerMaker.Get()}</key>
<dirty>{RandomGenerator.BoolMaker.Get()}</dirty>
<allowLoadOutsideTransaction>{RandomGenerator.BoolMaker.Get()}</allowLoadOutsideTransaction>
</exchangeRateChanges>
<cashTypes class=""org.hibernate.collection.internal.PersistentList"">
<initialized>{RandomGenerator.BoolMaker.Get()}</initialized>
<owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
<cachedSize>{RandomGenerator.StringMaker.Get()}</cachedSize>
<role>com.fanap.domain.gl.currencies.Currency.cashTypes</role>
<key class=""long"">{RandomGenerator.IntegerMaker.Get()}</key>
<dirty>{RandomGenerator.BoolMaker.Get()}</dirty>
<allowLoadOutsideTransaction>false</allowLoadOutsideTransaction>
</cashTypes>
<swiftInfo>
<isoCode>{RandomGenerator.IntegerMaker.Get()}</isoCode>
<swiftCode>{RandomGenerator.StringMaker.Get()}</swiftCode>
<currency reference=""../..""/>
<id>{RandomGenerator.IntegerMaker.Get()}</id>
<version>{RandomGenerator.IntegerMaker.Get()}</version>
</swiftInfo>
<referenceCurrency reference=""..""/>
<id>{RandomGenerator.IntegerMaker.Get()}</id>
<version>{RandomGenerator.IntegerMaker.Get()}</version>
<manualId>{RandomGenerator.IntegerMaker.Get()}</manualId>
<enable>{RandomGenerator.BoolMaker.Get()}</enable>
</currency>
<recieverName>{RandomGenerator.StringMaker.Get()}</recieverName>
<recieverLastName>{RandomGenerator.StringMaker.Get()}</recieverLastName>
<destBranchName></destBranchName>
<recieverDepositNumber>{RandomGenerator.StringMaker.Get()}</recieverDepositNumber>
<userReferenceNumber>{RandomGenerator.StringMaker.Get()}</userReferenceNumber>
<creationTime>{RandomGenerator.StringMaker.Get()}</creationTime>
<creationDate>{RandomGenerator.StringMaker.Get()}</creationDate>
<statusCode>{RandomGenerator.StringMaker.Get()}</statusCode>
<statusValue>{RandomGenerator.StringMaker.Get()}</statusValue>
<transactionChannelType>{RandomGenerator.StringMaker.Get()}</transactionChannelType>
<description>{RandomGenerator.StringMaker.Get()}</description>
<senderDepositNumber>{RandomGenerator.StringMaker.Get()}</senderDepositNumber>
<instructionId></instructionId>
<detail>{RandomGenerator.StringMaker.Get()}</detail>
<detailType>{RandomGenerator.StringMaker.Get()}</detailType>
<senderShahabCode>{RandomGenerator.StringMaker.Get()}</senderShahabCode>
<senderPostalCode>{RandomGenerator.StringMaker.Get()}</senderPostalCode>
<destBankName>{RandomGenerator.StringMaker.Get()}</destBankName>
<registrantCustomerNumber>{RandomGenerator.StringMaker.Get()}</registrantCustomerNumber>
<fileUniqueIdentifier>{RandomGenerator.StringMaker.Get()}</fileUniqueIdentifier>
<asyncTrackerId>{RandomGenerator.StringMaker.Get()}</asyncTrackerId>
<rsCode>SATNA_01</rsCode>
<transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
<otherValues/>
<errorMessage></errorMessage>
<responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
<requestId></requestId>
</com.fanap.business.satna.valueobjects.C2CReturnVO>
<com.fanap.business.satna.valueobjects.C2CReturnVO>
<senderReturnDepositNumber>{RandomGenerator.StringMaker.Get()}</senderReturnDepositNumber>
<senderCustomerNumber>{RandomGenerator.StringMaker.Get()}</senderCustomerNumber>
<senderName>{RandomGenerator.StringMaker.Get()}</senderName>
<senderLastName>{RandomGenerator.StringMaker.Get()}</senderLastName>
<senderNationalCode>{RandomGenerator.StringMaker.Get()}</senderNationalCode>
<cost>80</cost>
<currency>
<centralBankCode>{RandomGenerator.IntegerMaker.Get()}</centralBankCode>
<foreignName>{RandomGenerator.StringMaker.Get()}</foreignName>
<globalCode>{RandomGenerator.StringMaker.Get()}</globalCode>
<marketRate>{RandomGenerator.StringMaker.Get()}</marketRate>
<name>{RandomGenerator.StringMaker.Get()}</name>
<reference>{RandomGenerator.BoolMaker.Get()}</reference>
<exchangeRateChanges class=""org.hibernate.collection.internal.PersistentSet"">
<initialized>{RandomGenerator.BoolMaker.Get()}</initialized>
<owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
<cachedSize>{RandomGenerator.IntegerMaker.Get()}</cachedSize>
<role>com.fanap.domain.gl.currencies.Currency.exchangeRateChanges</role>
<key class=""long"">{RandomGenerator.IntegerMaker.Get()}</key>
<dirty>false</dirty>
<allowLoadOutsideTransaction>{RandomGenerator.BoolMaker.Get()}</allowLoadOutsideTransaction>
</exchangeRateChanges>
<cashTypes class=""org.hibernate.collection.internal.PersistentList"">
<initialized>{RandomGenerator.BoolMaker.Get()}</initialized>
<owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
<cachedSize>{RandomGenerator.StringMaker.Get()}</cachedSize>
<role>com.fanap.domain.gl.currencies.Currency.cashTypes</role>
<key class=""long"">{RandomGenerator.IntegerMaker.Get()}</key>
<dirty>{RandomGenerator.BoolMaker.Get()}</dirty>
<allowLoadOutsideTransaction>{RandomGenerator.BoolMaker.Get()}</allowLoadOutsideTransaction>
</cashTypes>
<swiftInfo>
<isoCode>{RandomGenerator.IntegerMaker.Get()}</isoCode>
<swiftCode>{RandomGenerator.StringMaker.Get()}</swiftCode>
<currency reference=""../..""/>
<id>{RandomGenerator.IntegerMaker.Get()}</id>
<version>{RandomGenerator.IntegerMaker.Get()}</version>
</swiftInfo>
<referenceCurrency reference=""..""/>
<id>1087</id>
<version>295</version>
<manualId>222</manualId>
<enable>true</enable>
</currency>
<recieverName>{RandomGenerator.IntegerMaker.Get()}</recieverName>
<recieverLastName>{RandomGenerator.IntegerMaker.Get()}</recieverLastName>
<destBranchName></destBranchName>
<recieverDepositNumber>{RandomGenerator.IntegerMaker.Get()}</recieverDepositNumber>
<userReferenceNumber>{RandomGenerator.IntegerMaker.Get()}</userReferenceNumber>
<creationTime>{RandomGenerator.IntegerMaker.Get()}</creationTime>
<creationDate>{RandomGenerator.IntegerMaker.Get()}</creationDate>
<statusCode>{RandomGenerator.IntegerMaker.Get()}</statusCode>
<statusValue>{RandomGenerator.IntegerMaker.Get()}</statusValue>
<transactionChannelType>{RandomGenerator.IntegerMaker.Get()}</transactionChannelType>
<description>{RandomGenerator.IntegerMaker.Get()}</description>
<senderDepositNumber>{RandomGenerator.StringMaker.Get()}</senderDepositNumber>
<instructionId></instructionId>
<detail>{RandomGenerator.IntegerMaker.Get()}</detail>
<detailType>{RandomGenerator.IntegerMaker.Get()}</detailType>
<senderShahabCode>{RandomGenerator.IntegerMaker.Get()}</senderShahabCode>
<senderPostalCode>{RandomGenerator.IntegerMaker.Get()}</senderPostalCode>
<destBankName>{RandomGenerator.IntegerMaker.Get()}</destBankName>
<registrantCustomerNumber>{RandomGenerator.IntegerMaker.Get()}</registrantCustomerNumber>
<fileUniqueIdentifier>{RandomGenerator.IntegerMaker.Get()}</fileUniqueIdentifier>
<asyncTrackerId>{RandomGenerator.IntegerMaker.Get()}</asyncTrackerId>
<rsCode>SATNA_01</rsCode>
<transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
<otherValues/>
<errorMessage></errorMessage>
<responseTimeMillis>{RandomGenerator.IntegerMaker.Get(0, 1000)}</responseTimeMillis>
<requestId></requestId>
</com.fanap.business.satna.valueobjects.C2CReturnVO>
</c2CReturnVOS>
<rsCode>SATNA_01</rsCode>
<transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
<otherValues reference=""../c2CReturnVOS/com.fanap.business.satna.valueobjects.C2CReturnVO[4]/otherValues""/>
<errorMessage></errorMessage>
<responseTimeMillis>{RandomGenerator.IntegerMaker.Get(0, 1000)}</responseTimeMillis>
<requestDateTime>1401/08/24-17:08.32.977</requestDateTime>
<responseDateTime>1401/08/24-17:08.32.977</responseDateTime>
</com.fanap.business.satna.valueobjects.RegisterGroupC2CMessageServiceVO>";

//            return $@"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
//  <cts>
//    <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
//      <id>{RandomGenerator.IntegerMaker.Get(0, 1000)}</id>
//      <transferMoneyBillNumber></transferMoneyBillNumber>
//      <endToEndId>{RandomGenerator.IntegerMaker.Get(0, 1000)}</endToEndId>
//      <registerDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</registerDate>
//      <address>{RandomGenerator.StringMaker.Get()}</address>
//      <customerNumber>{RandomGenerator.IntegerMaker.Get()}</customerNumber>
//      <postalCode>{RandomGenerator.StringMaker.Get()}</postalCode>
//      <mobileNumber>{RandomGenerator.IntegerMaker.Get(0, 1000)}</mobileNumber>
//      <destinationIBAN>{RandomGenerator.StringMaker.Get()}</destinationIBAN>
//      <transferDescription>{RandomGenerator.StringMaker.Get()}</transferDescription>
//      <nationalCode>{RandomGenerator.StringMaker.Get()}</nationalCode>
//      <registrantBranchCode>{RandomGenerator.IntegerMaker.Get()}</registrantBranchCode>
//      <dueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</dueDate>
//      <dueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</dueDate>
//      <amount>{RandomGenerator.IntegerMaker.Get()}</amount>
//      <sourceDepositNumber>{RandomGenerator.StringMaker.Get()}</sourceDepositNumber>
//      <senderReturnDepositNumber>{RandomGenerator.StringMaker.Get()}</senderReturnDepositNumber>
//      <registerTime>{RandomGenerator.StringMaker.Get()}</registerTime>
//      <receiverFullName>{RandomGenerator.StringMaker.Get()}</receiverFullName>
//      <fullName>{RandomGenerator.StringMaker.Get()}</fullName>
//      <phoneNumber>{RandomGenerator.StringMaker.Get()}</phoneNumber>
//      <depositIBAN>{RandomGenerator.StringMaker.Get()}</depositIBAN>
//      <destinationBankCode>{RandomGenerator.IntegerMaker.Get()}</destinationBankCode>
//      <destinationBankName>{RandomGenerator.StringMaker.Get()}</destinationBankName>
//      <detailType>{RandomGenerator.StringMaker.Get()}</detailType>
//      <state>{RandomGenerator.StringMaker.Get()}</state>
//      <shahabCode>{RandomGenerator.StringMaker.Get()}</shahabCode>
//      <nationality>{RandomGenerator.StringMaker.Get()}</nationality>
//      <isGroupCT>{RandomGenerator.BoolMaker.Get()}</isGroupCT>
//      <asyncTrackerId>{RandomGenerator.GenerateTransactionIdFourParts(string.Empty)}</asyncTrackerId>
//      <rsCode>{RandomGenerator.IntegerMaker.Get()}</rsCode>
//      <transactionCode>{RandomGenerator.GenerateTransactionIdFourParts(string.Empty)}</transactionCode>
//      <otherValues/>
//      <errorMessage></errorMessage>
//      <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
//      <requestId></requestId>
//    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
//  </cts>
//  <rsCode>ACH_01</rsCode>
//  <transactionCode>{RandomGenerator.GenerateTransactionIdFourParts(string.Empty)}</transactionCode>
//  <otherValues/>
//  <errorMessage></errorMessage>
//  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get(0, 1000)}</responseTimeMillis>
//  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
//  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
//</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
        }
        #endregion
    }
}
