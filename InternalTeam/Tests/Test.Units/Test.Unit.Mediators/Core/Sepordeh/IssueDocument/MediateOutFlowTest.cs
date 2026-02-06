using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Core.IssueDocument.Mediator>
    {
        public MediateOutFlowTest()
        {
            DispatcherMessage.AuthSchema = string.Empty;
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderSuccess.OutFlowValidData), MemberType = typeof(ResponseModelBuilderSuccess))]
        public async Task MediateOutFlow_ValidData_Success(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            var expectedTransactionId = AddTransaction();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var expectedResponse = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();

            Assert.True(actualResult.IsSuccess);
            Assert.Equal(inputTest.RsCode.Single(), actualResult.RsCode);

            Assert.Equal(expectedTransactionId, actualResult.TransactionId);
            Assert.Equal(expectedResponse.list.First().transactionCode, actualResult.TransactionCode);

            var transactionCodeInExtra = DispatcherMessage.GetExtraValue<string>("TransactionCode");
            Assert.NotEmpty(transactionCodeInExtra);
            var billPaymentResultInExtra = DispatcherMessage.GetExtraValue<string>("BillPaymentResult");
            Assert.NotEmpty(billPaymentResultInExtra);
            Assert.Equal(expectedResponse.list.First().currentAmount, billPaymentResultInExtra.GetJsonStrPropValue("ActualAmount"));
            Assert.Equal(expectedResponse.list.First().currentWithdrawableAmount, billPaymentResultInExtra.GetJsonStrPropValue("AvailableAmount"));
            Assert.Equal(expectedResponse.list.First().responseDateTime, billPaymentResultInExtra.GetJsonStrPropValue("ResponseDateTime"));

            var documentNumberInExtra = DispatcherMessage.GetExtraValue<string>("DocumentNumber");
            Assert.NotEmpty(documentNumberInExtra);

            var showDocumentNumberInExtra = DispatcherMessage.GetExtraValue<bool>("ShowDocumentNumber");
            if (showDocumentNumberInExtra)
            {
                Assert.Equal(documentNumberInExtra, actualResult.DocumentNumber);
            }

            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInvalidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_Unsuccess(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            var expectedTransactionId = AddTransaction();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.False(actualResult.IsSuccess);
            Assert.Equal(inputTest.RsCode.Single(), actualResult.RsCode);
            Assert.Equal(expectedTransactionId, actualResult.TransactionId);
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
        }

        #region Private Methods
        private string AddTransaction()
        {
            var issueTransaction = new ServiceBus.ApiGateway.Core.Business.TransactionModels.IssueTransaction
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163")
            };

            DispatcherMessage.Transactions.Add(new Transaction<ServiceBus.ApiGateway.Core.Business.TransactionModels.IssueTransaction>(issueTransaction.TransactionId, DispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
            return issueTransaction.TransactionId;
        }
        #endregion
    }
}
