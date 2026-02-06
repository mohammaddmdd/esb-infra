using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Microsoft.AspNetCore.Components.Forms;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferSatna
{
  public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.BatchTransferSatna.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new FileTransaction() });
        }
        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;
            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var actualSatna = actual.GetJsonPropValue("ResultData").JsonDeserialize<ResultDataModelTest>();
            Assert.Equal(expected.Element("requestDateTime").Value, actualSatna.TransactionDate);
            Assert.Equal(expected.Element("transactionCode").Value, actualSatna.TransactionCode);


            var expectedSatnaList = expected.Elements("cts").ToList();
            for (int i = 0; i < expectedSatnaList.Count(); i++)
            {
                var result = expectedSatnaList[i]?.Element("<com.fanap.business.satna.valueobjects.RegisterGroupC2CMessageServiceVO");
                Assert.Equal(result.Element("senderCustomerNumber").Value, actualSatna.Result[i].SenderCustomerNumber);
                Assert.Equal(result.Element("senderName").Value, actualSatna.Result[i].SenderName);
                Assert.Equal(result.Element("senderLastName").Value, actualSatna.Result[i].SenderLastName);
                Assert.Equal(result.Element("senderNationalCode").Value, actualSatna.Result[i].SenderNationalCode);
                Assert.Equal(result.Element("amount").Value, actualSatna.Result[i].Amount);
                Assert.Equal(result.Element("recieverName").Value, actualSatna.Result[i].RecieverName);
                Assert.Equal(result.Element("recieverLastName").Value, actualSatna.Result[i].RecieverLastName);
                Assert.Equal(result.Element("destBranchName").Value, actualSatna.Result[i].DestBranchName);
                Assert.Equal(result.Element("recieverDepositNumber").Value, actualSatna.Result[i].RecieverDepositNumber);
                Assert.Equal(result.Element("creationTime").Value, actualSatna.Result[i].CreationTime);
                Assert.Equal(result.Element("creationDate").Value, actualSatna.Result[i].CreationDate);
                Assert.Equal(result.Element("statusCode").Value, actualSatna.Result[i].StatusCode);
                Assert.Equal(result.Element("statusValue").Value, actualSatna.Result[i].StatusValue);
                Assert.Equal(result.Element("transactionChannelType").Value, actualSatna.Result[i].TransactionChannelType);
                Assert.Equal(result.Element("description").Value, actualSatna.Result[i].Description);
                Assert.Equal(result.Element("senderDepositNumber").Value, actualSatna.Result[i].SenderDepositNumber);
                Assert.Equal(result.Element("instructionId").Value, actualSatna.Result[i].InstructionId);
                Assert.Equal(result.Element("detail").Value, actualSatna.Result[i].Detail);
                Assert.Equal(result.Element("detailType").Value, actualSatna.Result[i].DetailType);
                Assert.Equal(result.Element("senderShahabCode").Value, actualSatna.Result[i].SenderShahabCode);
                Assert.Equal(result.Element("commissionDepositNumber").Value, actualSatna.Result[i].CommissionDepositNumber);
                Assert.Equal(result.Element("commissionAmount").Value, actualSatna.Result[i].CommissionAmount);
                Assert.Equal(result.Element("senderPostalCode").Value, actualSatna.Result[i].SenderPostalCode);
                Assert.Equal(result.Element("destBankName").Value, actualSatna.Result[i].DestBankName);
                Assert.Equal(result.Element("registrantCustomerNumber").Value, actualSatna.Result[i].RegistrantCustomerNumber);
                Assert.Equal(result.Element("fileUniqueIdentifier").Value, actualSatna.Result[i].FileUniqueIdentifier);
                Assert.Equal(result.Element("asyncTrackerId").Value, actualSatna.Result[i].AsyncTrackerId);
            }
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}