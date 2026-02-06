using Xunit;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using FluentAssertions;
using Test.Unit.Mediators.Ipg.BillPayment.Builders.ResponseModels;
using Test.Unit.Mediators.Ipg.BillPayment.Builders.ResultModels;
using Mediator.Ipg.BillPayment.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Ipg.BillPayment
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ipg.BillPayment.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultModelBuilder _resultModelBuilder;
        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultModelBuilder = new ResultModelBuilder();
            DispatcherMessage.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>()
            {
                new ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction()
                {
                    TransactionObject=new BillPaymentTransaction()
                }
            };
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_IpgSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessModel;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = XmlHelper.CreateInstanceFromXml<BillPaymentActionResult>(_responseModelBuilder.SuccessModel);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.Create(response);
            var transaction = (BillPaymentTransaction)DispatcherMessage.Transactions.Last().TransactionObject;
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expectedResultData.RefrenceNumber, actual.RefrenceNumber);
            Assert.Equal(expectedResultData.SeqNumber, actual.SeqNumber);
            Assert.Equal(expectedResultData.TransDate, actual.TransDate);
            Assert.Equal(transaction.ReferenceNumber, actual.RefrenceNumber.ToString());
            Assert.Equal(transaction.SeqNumber, actual.SeqNumber.ToString());
        }

        [Fact]
        public async Task MediateOutFlow_IpgFailedResponseModel_FailedResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.FailedModel;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = XmlHelper.CreateInstanceFromXml<BillPaymentActionResult>(_responseModelBuilder.FailedModel);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.Create(response);
            var transaction = (BillPaymentTransaction)DispatcherMessage.Transactions.Last().TransactionObject;

            Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(expectedResultData.RefrenceNumber, actual.RefrenceNumber);
            Assert.Equal(expectedResultData.SeqNumber, actual.SeqNumber);
            Assert.Equal(expectedResultData.TransDate, actual.TransDate);
            Assert.Equal(transaction.ReferenceNumber, actual.RefrenceNumber.ToString());
            Assert.Equal(transaction.SeqNumber, actual.SeqNumber.ToString());
        }
    }
}
