using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchSatnaDetails.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.satna.valueobjects.C2CReturnVOs>
                                <c2CReturnVOList>
                                  <com.fanap.business.satna.valueobjects.C2CReturnVO>
                                    <senderReturnDepositNumber>{RandomGenerator.StringMaker.Get()}</senderReturnDepositNumber>
                                    <senderCustomerNumber>{RandomGenerator.IntegerMaker.Get()}</senderCustomerNumber>
                                    <senderName>{RandomGenerator.StringMaker.Get()}</senderName>
                                    <senderLastName>{RandomGenerator.StringMaker.Get()}</senderLastName>
                                    <cost>{RandomGenerator.IntegerMaker.Get()}</cost>
                                    <recieverName>{RandomGenerator.IntegerMaker.Get()}</recieverName>
                                    <recieverLastName>{RandomGenerator.IntegerMaker.Get()}</recieverLastName>
                                    <destBankName>{RandomGenerator.StringMaker.Get()}</destBankName>
                                    <destBranchName></destBranchName>
                                    <recieverDepositNumber>{RandomGenerator.StringMaker.Get()}</recieverDepositNumber>
                                    <userReferenceNumber>{RandomGenerator.StringMaker.Get()}</userReferenceNumber>
                                    <referenceNumber>{RandomGenerator.StringMaker.Get()}</referenceNumber>
                                    <creationTime>{RandomGenerator.StringMaker.Get()}</creationTime>
                                    <creationDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</creationDate>
                                    <userName>{RandomGenerator.StringMaker.Get()}</userName>
                                    <statusCode>{RandomGenerator.StringMaker.Get()}</statusCode>
                                    <statusValue>{RandomGenerator.StringMaker.Get()}</statusValue>
                                    <transactionChannelType>{RandomGenerator.StringMaker.Get()}</transactionChannelType>
                                    <transactionNumber>{RandomGenerator.StringMaker.Get()}</transactionNumber>
                                    <documentNumber>{RandomGenerator.StringMaker.Get()}</documentNumber>
                                    <senderDepositNumber>{RandomGenerator.StringMaker.Get()}</senderDepositNumber>
                                    <dueDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</dueDate>
                                    <senderIban>{RandomGenerator.StringMaker.Get()}</senderIban>
                                    <rsCode>SATNA_01</rsCode>
                                    <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                                    <otherValues/>
                                    <errorMessage></errorMessage>
                                    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                                    <requestId></requestId>
                                  </com.fanap.business.satna.valueobjects.C2CReturnVO>
                                </c2CReturnVOList>
                                <count>{RandomGenerator.IntegerMaker.Get()}</count>
                                <rsCode>SATNA_01</rsCode>
                                <transactionCode></transactionCode>
                                <otherValues/>
                                <errorMessage></errorMessage>
                                <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                                <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                                <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                                </com.fanap.business.satna.valueobjects.C2CReturnVOs>";
        }
        #endregion
    }
}
