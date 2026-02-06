using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.satna.valueobjects.C2CReturnVO>
  <senderReturnDepositNumber>{RandomGenerator.StringMaker.Get()}</senderReturnDepositNumber>
  <senderCustomerNumber>{RandomGenerator.IntegerMaker.Get(2000,2010)}</senderCustomerNumber>
  <senderName>{RandomGenerator.StringMaker.Get()}</senderName>
  <senderLastName>{RandomGenerator.StringMaker.Get()}</senderLastName>
  <senderNationalCode>{RandomGenerator.IntegerMaker.Get(1, 1000)}</senderNationalCode>
  <cost>{RandomGenerator.IntegerMaker.Get(1, 1000)}</cost>
  <currency>
    <centralBankCode>{RandomGenerator.IntegerMaker.Get(1, 1000)}</centralBankCode>
    <foreignName>{RandomGenerator.StringMaker.Get()}</foreignName>
    <globalCode>{RandomGenerator.IntegerMaker.Get(1, 1000)}</globalCode>
    <marketRate>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</marketRate>
    <name>{RandomGenerator.StringMaker.Get()}</name>
    <reference>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</reference>
    <exchangeRateChanges class=""org.hibernate.collection.internal.PersistentSet"">
      <isTempSession>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</isTempSession>
      <initialized>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</initialized>
      <owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
      <cachedSize>{RandomGenerator.IntegerMaker.Get(-1,0)}</cachedSize>
      <role>com.fanap.domain.gl.currencies.Currency.exchangeRateChanges</role>
      <key class=""long"">{RandomGenerator.LongMaker.Get(1000, 1008)}</key>
      <dirty>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</dirty>
      <allowLoadOutsideTransaction>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</allowLoadOutsideTransaction>
    </exchangeRateChanges>
    <cashTypes class=""org.hibernate.collection.internal.PersistentList"">
      <isTempSession>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</isTempSession>
      <initialized>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</initialized>
      <owner class=""com.fanap.domain.gl.currencies.Currency"" reference=""../..""/>
      <cachedSize>{RandomGenerator.IntegerMaker.Get(1, 1000)}</cachedSize>
      <role>{RandomGenerator.StringMaker.Get()}</role>
      <key class=""long"">{RandomGenerator.IntegerMaker.Get(1000, 1087)}</key>
      <dirty>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</dirty>
      <allowLoadOutsideTransaction>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</allowLoadOutsideTransaction>
    </cashTypes>
    <swiftInfo>
      <isoCode>{RandomGenerator.LongMaker.Get()}</isoCode>
      <swiftCode>{RandomGenerator.StringMaker.Get()}</swiftCode>
      <currency reference=""../..""/>
      <id>{RandomGenerator.IntegerMaker.Get(0,1000)}</id>
      <version>{RandomGenerator.IntegerMaker.Get(1,4)}</version>
    </swiftInfo>
    <referenceCurrency reference=""..""/>
    <id>{RandomGenerator.IntegerMaker.Get(1,1000)}</id>
    <version>{RandomGenerator.IntegerMaker.Get(1, 1000)}</version>
    <manualId>{RandomGenerator.IntegerMaker.Get(1, 1000)}</manualId>
    <enable>{RandomGenerator.BoolMaker.Get().ToString().ToLower()}</enable>
  </currency>
  <recieverName>{RandomGenerator.StringMaker.Get()}</recieverName>
  <recieverLastName>{RandomGenerator.StringMaker.Get()}</recieverLastName>
  <destBankName>{RandomGenerator.StringMaker.Get()}</destBankName>
  <destBranchName></destBranchName>
  <recieverDepositNumber>{RandomGenerator.StringMaker.Get()}</recieverDepositNumber>
  <userReferenceNumber>{RandomGenerator.IntegerMaker.Get(1,1000)}</userReferenceNumber>
  <transactionChannelType>{RandomGenerator.StringMaker.Get()}</transactionChannelType>
  <description>{RandomGenerator.StringMaker.Get()}</description>
  <senderDepositNumber>{RandomGenerator.StringMaker.Get()}</senderDepositNumber>
  <instructionId>{RandomGenerator.StringMaker.Get()}</instructionId>
  <detail>{RandomGenerator.StringMaker.Get()}</detail>
  <detailType>{RandomGenerator.StringMaker.Get()}</detailType>
  <senderShahabCode>{RandomGenerator.StringMaker.Get()}</senderShahabCode>
  <commissionDepositNumber>{RandomGenerator.StringMaker.Get()}</commissionDepositNumber>
  <senderPostalCode>{RandomGenerator.StringMaker.Get()}</senderPostalCode>
  <rsCode>SATNA_01</rsCode>
  <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
</com.fanap.business.satna.valueobjects.C2CReturnVO>";
        }
        #endregion
    }
}