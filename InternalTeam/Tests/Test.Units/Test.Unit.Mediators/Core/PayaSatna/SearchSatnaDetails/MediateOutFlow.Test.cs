using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.SearchSatnaDetails.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.SearchSatnaDetails.Models;
using Test.Unit.Mediators.Core.PayaSatna.SearchSatnaDetails.Shared;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchSatnaDetails
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchSatnaDetails.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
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

            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var expectedSatnaList = expected.Elements("com.fanap.business.satna.valueobjects.C2CReturnVO").ToList();
            var actualSatnaList = actual.GetJsonPropValue("ResultData").JsonDeserialize<List<Result>>();
            for (int i = 0; i < expectedSatnaList.Count(); i++)
            {
                Assert.Equal(expectedSatnaList[i].Element("senderReturnDepositNumber").Value, actualSatnaList[i].SourceReturnDepositNumber);
                Assert.Equal(expectedSatnaList[i].Element("senderCustomerNumber").Value, actualSatnaList[i].SourceCustomerNumber);
                Assert.Equal(expectedSatnaList[i].Element("senderName").Value, actualSatnaList[i].SourceName);
                Assert.Equal(expectedSatnaList[i].Element("senderLastName").Value, actualSatnaList[i].SourceLastName);
                Assert.Equal(expectedSatnaList[i].Element("cost").Value, actualSatnaList[i].Amount);
                Assert.Equal(expectedSatnaList[i].Element("recieverName").Value, actualSatnaList[i].RecieverName);
                Assert.Equal(expectedSatnaList[i].Element("recieverLastName").Value, actualSatnaList[i].RecieverLastName);
                Assert.Equal(expectedSatnaList[i].Element("destBankName").Value, actualSatnaList[i].DestinationBankName);
                Assert.Equal(expectedSatnaList[i].Element("destBranchName").Value, actualSatnaList[i].DestinationBranchName);
                Assert.Equal(expectedSatnaList[i].Element("recieverDepositNumber").Value, actualSatnaList[i].RecieverDepositNumber);
                Assert.Equal(expectedSatnaList[i].Element("userReferenceNumber").Value, actualSatnaList[i].UserReferenceNumber);
                Assert.Equal(expectedSatnaList[i].Element("referenceNumber").Value, actualSatnaList[i].ReferenceNumber);
                Assert.Equal(expectedSatnaList[i].Element("creationTime").Value, actualSatnaList[i].CreationTime);
                Assert.Equal(expectedSatnaList[i].Element("creationDate").Value, actualSatnaList[i].CreationDate);
                Assert.Equal(expectedSatnaList[i].Element("userName").Value, actualSatnaList[i].UserName);
                Assert.Equal(expectedSatnaList[i].Element("sendDate").Value, actualSatnaList[i].SendDate);
                Assert.Equal(expectedSatnaList[i].Element("sendTime").Value, actualSatnaList[i].SendTime);
                Assert.Equal(expectedSatnaList[i].Element("statusCode").Value, actualSatnaList[i].StatusCode);
                Assert.Equal(expectedSatnaList[i].Element("statusValue").Value, actualSatnaList[i].StatusValue);
                Assert.Equal(expectedSatnaList[i].Element("transactionChannelType").Value, actualSatnaList[i].TransactionChannelType);
                Assert.Equal(expectedSatnaList[i].Element("senderIban").Value, actualSatnaList[i].SourceIban);
                Assert.Equal(expectedSatnaList[i].Element("dueDate").Value, actualSatnaList[i].DueDate);
                Assert.Equal(expectedSatnaList[i].Element("documentNumber").Value, actualSatnaList[i].DocumentNumber);
                Assert.Equal(expectedSatnaList[i].Element("transactionNumber").Value, actualSatnaList[i].TransactionNumber);
                Assert.Equal(expectedSatnaList[i].Element("destBankCode").Value, actualSatnaList[i].DestinationBankCode);
                Assert.Equal(expectedSatnaList[i].Element("destBankSwiftCode").Value, actualSatnaList[i].DestinationBankSwiftCode);
                Assert.Equal(expectedSatnaList[i].Element("senderDepositNumber").Value, actualSatnaList[i].SenderDepositNumber);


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
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
