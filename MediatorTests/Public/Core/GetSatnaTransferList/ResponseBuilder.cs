using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace MediatorTests.Public.Core.GetSatnaTransferList
{
    internal class ResponseBuilder
    {
        #region private fields
        private readonly string _senderReturnDepositNumber = Faker.RandomNumber.Next(100000, 100000000).ToString();
        private readonly string _senderReturnDepositNumber2 = Faker.RandomNumber.Next(100000, 100000000).ToString();
        private readonly string _senderCustomerNumber = Faker.RandomNumber.Next(10000, 99999).ToString();
        private readonly string _senderCustomerNumber2 = Faker.RandomNumber.Next(10000, 99999).ToString();
        private readonly string _senderName = Faker.Name.First();
        private readonly string _senderName2 = Faker.Name.First();
        private readonly string _senderLastName = Faker.Name.Last();
        private readonly string _senderLastName2 = Faker.Name.Last();
        private readonly string _cost = Faker.RandomNumber.Next(1, 100).ToString();
        private readonly string _cost2 = Faker.RandomNumber.Next(1, 100).ToString();
        private readonly string _recieverName = Faker.Name.First();
        private readonly string _recieverName2 = Faker.Name.First();
        private readonly string _recieverLastName = Faker.Name.Last();
        private readonly string _recieverLastName2 = Faker.Name.Last();
        private readonly string _destBankName = "توسعه تعاون";
        private readonly string _destBankName2 = "پاسارگاد";
        private readonly string _destBranchName = "";
        private readonly string _recieverDepositNumber = "IR270220180205112452320001";
        private readonly string _recieverDepositNumber2 = "IR270220180205112452320005";
        private readonly string _userReferenceNumber = "139907260571000013";
        private readonly string _userReferenceNumber2 = "139907260571000018";
        private readonly string _creationTime = "09:37:44";
        private readonly string _creationTime2 = "19:37:44";
        private readonly string _creationDate = "1399/07/26";
        private readonly string _creationDate2 = "1399/08/26";
        private readonly string _userName = "مدير سيستم";
        private readonly string _userName2 = "مدير سيستم";
        private readonly string _statusCode = "REGISTERED_IN_BRANCH";
        private readonly string _statusValue = "ثبت شده در شعبه";
        private readonly string _transactionChannelType = "TELLER";
        private readonly string _senderIban = "IR330570038580011433265101";
        private readonly string _senderIban2 = "IR330570038580011433265108";
        private readonly string _rsCode = "-1";
        private readonly string transactionCode = "-1";
        private readonly string _responseTimeMillis = "0";
        private readonly string _coreSuccessRsCode = "SATNA_01";
        private readonly string _coreUnSuccessResponse = "SATNA_02";

        #endregion

        public string BuildCoreSuccessResponse()
        {
            return buildCoreResponseWith(_coreSuccessRsCode);
        }
        
        public string BuildCoreUnsuccessResponse()
        {
            return buildCoreResponseWith(_coreUnSuccessResponse);
        }

        public List<EsbResultData> BuildSuccessExpectedEsbResponse()
        {
            return new List<EsbResultData> { BuildEsbResultData1(), BuildEsbResultData2() };
        }

        #region  private methods

        private string buildCoreResponseWith(string coreRsCode)
        {
            return $@"<com.fanap.business.satna.valueobjects.C2CReturnVOs>
                      <c2CReturnVOList>
                        <com.fanap.business.satna.valueobjects.C2CReturnVO>
                          <senderReturnDepositNumber>{_senderReturnDepositNumber}</senderReturnDepositNumber>
                          <senderCustomerNumber>{_senderCustomerNumber}</senderCustomerNumber>
                          <senderName>{_senderName}</senderName>
                          <senderLastName>{_senderLastName}</senderLastName>
                          <cost>{_cost}</cost>
                          <recieverName>{_recieverName}</recieverName>
                          <recieverLastName>{_recieverLastName}</recieverLastName>
                          <destBankName>{_destBankName}</destBankName>
                          <destBranchName>{_destBranchName}</destBranchName>
                          <recieverDepositNumber>{_recieverDepositNumber}</recieverDepositNumber>
                          <userReferenceNumber>{_userReferenceNumber}</userReferenceNumber>
                          <creationTime>{_creationTime}</creationTime>
                          <creationDate>{_creationDate}</creationDate>
                          <userName>{_userName}</userName>
                          <statusCode>{_statusCode}</statusCode>
                          <statusValue>{_statusValue}</statusValue>
                          <transactionChannelType>{_transactionChannelType}</transactionChannelType>
                          <senderIban>{_senderIban}</senderIban>
                          <rsCode>{_rsCode}</rsCode>
                          <transactionCode>{transactionCode}</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{_responseTimeMillis}</responseTimeMillis>
                          <requestId></requestId>
                        </com.fanap.business.satna.valueobjects.C2CReturnVO>
                        <com.fanap.business.satna.valueobjects.C2CReturnVO>
                          <senderReturnDepositNumber>{_senderReturnDepositNumber2}</senderReturnDepositNumber>
                          <senderCustomerNumber>{_senderCustomerNumber2}</senderCustomerNumber>
                          <senderName>{_senderName2}</senderName>
                          <senderLastName>{_senderLastName2}</senderLastName>
                          <cost>{_cost2}</cost>
                          <recieverName>{_recieverName2}</recieverName>
                          <recieverLastName>{_recieverLastName2}</recieverLastName>
                          <destBankName>{_destBankName2}</destBankName>
                          <destBranchName>{_destBranchName}</destBranchName>
                          <recieverDepositNumber>{_recieverDepositNumber2}</recieverDepositNumber>
                          <userReferenceNumber>{_userReferenceNumber2}</userReferenceNumber>
                          <creationTime>{_creationTime2}</creationTime>
                          <creationDate>{_creationDate2}</creationDate>
                          <userName>{_userName2}</userName>
                          <statusCode>{_statusCode}</statusCode>
                          <statusValue>{_statusValue}</statusValue>
                          <transactionChannelType>{_transactionChannelType}</transactionChannelType>
                          <senderIban>{_senderIban2}</senderIban>
                          <rsCode>{_rsCode}</rsCode>
                          <transactionCode>{transactionCode}</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{_responseTimeMillis}</responseTimeMillis>
                          <requestId></requestId>
                        </com.fanap.business.satna.valueobjects.C2CReturnVO>
                      </c2CReturnVOList>
                      <count>89</count>
                      <rsCode>{coreRsCode}</rsCode>
                      <transactionCode></transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>11996</responseTimeMillis>
                      <requestDateTime>1399/09/05-08:30.17.963</requestDateTime>
                      <responseDateTime>1399/09/05-08:30.29.959</responseDateTime>
                    </com.fanap.business.satna.valueobjects.C2CReturnVOs>";
        }

        private EsbResultData BuildEsbResultData1()
        {
            return new EsbResultData
            {
                SenderReturnDepositNumber = _senderReturnDepositNumber,
                SenderCustomerNumber = _senderCustomerNumber,
                SenderName = _senderName,
                SenderLastName = _senderLastName,
                Cost = _cost,
                RecieverName = _recieverName,
                RecieverLastName = _recieverLastName,
                DestBankName = _destBankName,
                DestBranchName = _destBranchName,
                RecieverDepositNumber = _recieverDepositNumber,
                UserReferenceNumber = _userReferenceNumber,
                CreationTime = _creationTime,
                CreationDate = _creationDate,
                UserName = _userName,
                StatusCode = _statusCode,
                StatusValue = _statusValue,
                TransactionChannelType = _transactionChannelType,
                SenderIban = _senderIban
            };
        }

        private EsbResultData BuildEsbResultData2()
        {
            return new EsbResultData
            {
                SenderReturnDepositNumber = _senderReturnDepositNumber2,
                SenderCustomerNumber = _senderCustomerNumber2,
                SenderName = _senderName2,
                SenderLastName = _senderLastName2,
                Cost = _cost2,
                RecieverName = _recieverName2,
                RecieverLastName = _recieverLastName2,
                DestBankName = _destBankName2,
                DestBranchName = _destBranchName,
                RecieverDepositNumber = _recieverDepositNumber2,
                UserReferenceNumber = _userReferenceNumber2,
                CreationTime = _creationTime2,
                CreationDate = _creationDate2,
                UserName = _userName2,
                StatusCode = _statusCode,
                StatusValue = _statusValue,
                TransactionChannelType = _transactionChannelType,
                SenderIban = _senderIban2
            };
        }

        #endregion

    }

    internal class EsbResultData
    {
        public string SenderReturnDepositNumber { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string SenderName { get; set; }
        public string SenderLastName { get; set; }
        public string Cost { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestBankName { get; set; }
        public string DestBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string UserName { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string SenderIban { get; set; }
    }
}
