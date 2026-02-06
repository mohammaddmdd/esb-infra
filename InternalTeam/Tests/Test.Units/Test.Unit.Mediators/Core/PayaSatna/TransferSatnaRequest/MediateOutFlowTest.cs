
using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Models;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Shared;
//using static Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Models.ResultModel;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Shared
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.TransferSatnaRequest.Mediator>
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
            AddTransaction();

            DispatcherMessage.StaticValues.Add("IsExternalCall", "true");
            DispatcherMessage.MediatorNamespace = "Mediator.TransferSatnaRequest";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));


            var expectedPayaList = expected.Elements("com.fanap.business.satna.valueobjects.C2CReturnVO").ToList();
            for (int i = 0; i < expectedPayaList.Count(); i++)
            {
                Assert.Equal(expectedPayaList[i].Element("amount").Value, actual.GetJsonPropValue("Amount"));
                Assert.Equal(expectedPayaList[i].Element("receiverFullName").Value, actual.GetJsonPropValue("RecieverFullNam"));
                Assert.Equal(expectedPayaList[i].Element("destinationIBAN").Value, actual.GetJsonPropValue("DestinationIba"));
                Assert.Equal(expectedPayaList[i].Element("transferDescription").Value, actual.GetJsonPropValue("Description"));
                Assert.Equal(expectedPayaList[i].Element("dueDate").Value, actual.GetJsonPropValue("TransactionDate"));
                Assert.Equal(expectedPayaList[i].Element("endToEndId").Value, actual.GetJsonPropValue("EndToEndId"));
                Assert.Equal(expectedPayaList[i].Element("transactionCode").Value, actual.GetJsonPropValue("TransactionCode"));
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

            AddTransaction();
            DispatcherMessage.EndPointResponse = requestBody;

            DispatcherMessage.StaticValues.Add("IsExternalCall", "true");
            DispatcherMessage.MediatorNamespace = "Mediator.TransferSatnaRequest";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

        private void AddTransaction()
        {
            var transactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty);
            var satnaDetail = new SatnaTransaction
            {
                IsSuccess = RandomGenerator.BoolMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.Get(),
                DestinationIBAN = RandomGenerator.StringMaker.Get(10),
                NationalCode = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get().ToString(),
                SourceDepositNumber = RandomGenerator.StringMaker.Get(),
                DepositIBAN = RandomGenerator.StringMaker.Get(),
                TransactionId = transactionId,
                TransactionCode = RandomGenerator.StringMaker.Get(),
                SpecialNumber = RandomGenerator.StringMaker.Get(),
                FullName = RandomGenerator.StringMaker.Get(),
                AccountType = RandomGenerator.StringMaker.Get(),
                DestAccount = RandomGenerator.StringMaker.Get(),
                Date = RandomGenerator.StringMaker.Get(),
                UserReferenceNumber = RandomGenerator.StringMaker.Get(),
                ErrorCode = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                IsAutoVerify = RandomGenerator.BoolMaker.Get(),
                IsDirectVerify = RandomGenerator.BoolMaker.Get(),
                ActivationDateTime = null,
                Branch = RandomGenerator.StringMaker.Get()
            };

            DispatcherMessage.Transactions.Add(new Transaction<SatnaTransaction>(transactionId,
                       DispatcherMessage.ClientId, satnaDetail, TransactionKind.Paya));
        }
    }
}