using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Microsoft.AspNetCore.Components.Forms;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Core.BatchTransferPaya.Mediator>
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

            var actualPaya = actual.GetJsonPropValue("ResultData").JsonDeserialize<ResultDataModel>();
            Assert.Equal(expected.Element("requestDateTime").Value, actualPaya.TransactionDate);
            Assert.Equal(expected.Element("transactionCode").Value, actualPaya.TransactionCode);


            var expectedPayaList = expected.Elements("cts").ToList();
            for (int i = 0; i < actualPaya.Result.Count(); i++)
            {
                var result = expectedPayaList[i].Element("com.fanap.business.ach.valueobjects.CTRequestReturnResult");
                Assert.Equal(long.Parse(result.Element("id").Value), actualPaya.Result[i].Id);
                Assert.Equal(result.Element("transferMoneyBillNumber").Value, actualPaya.Result[i].TransferMoneyBillNumber);
                Assert.Equal(result.Element("endToEndId").Value, actualPaya.Result[i].EndToEndId);
                Assert.Equal(result.Element("registerDate").Value, actualPaya.Result[i].RegisterDate);
                Assert.Equal(result.Element("address").Value, actualPaya.Result[i].Address);
                Assert.Equal(result.Element("customerNumber").Value, actualPaya.Result[i].CustomerNumber);
                Assert.Equal(result.Element("postalCode").Value, actualPaya.Result[i].PostalCode);
                Assert.Equal(result.Element("destinationIBAN").Value, actualPaya.Result[i].DestinationIban);
                Assert.Equal(result.Element("transferDescription").Value, actualPaya.Result[i].TransferDescription);
                Assert.Equal(result.Element("nationalCode").Value, actualPaya.Result[i].NationalCode);
                Assert.Equal(result.Element("registrantBranchCode").Value, actualPaya.Result[i].RegistrantBranchCode);
                Assert.Equal(decimal.Parse(result.Element("amount").Value), actualPaya.Result[i].Amount);
                Assert.Equal(result.Element("sourceDepositNumber").Value, actualPaya.Result[i].SourceDepositNumber);
                Assert.Equal(result.Element("senderReturnDepositNumber").Value, actualPaya.Result[i].SenderReturnDepositNumber);
                Assert.Equal(result.Element("registerTime").Value, actualPaya.Result[i].RegisterTime);
                Assert.Equal(result.Element("receiverFullName").Value, actualPaya.Result[i].ReceiverFullName);
                Assert.Equal(result.Element("fullName").Value, actualPaya.Result[i].FullName);
                Assert.Equal(result.Element("phoneNumber").Value, actualPaya.Result[i].PhoneNumber);
                Assert.Equal(result.Element("depositIBAN").Value, actualPaya.Result[i].DepositIban);
                Assert.Equal(result.Element("destinationBankCode").Value, actualPaya.Result[i].DestinationBankCode);
                Assert.Equal(result.Element("destinationBankName").Value, actualPaya.Result[i].DestinationBankName);
                Assert.Equal(result.Element("state").Value, actualPaya.Result[i].State);
                Assert.Equal(result.Element("commissionDepositNumber").Value, actualPaya.Result[i].CommissionDepositNumber);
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
