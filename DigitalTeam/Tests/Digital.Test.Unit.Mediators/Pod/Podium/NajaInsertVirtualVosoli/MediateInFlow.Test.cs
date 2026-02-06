using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.Token], DispatcherMessage.RequestHeaders["_token_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.TokenIssuer], DispatcherMessage.RequestHeaders["_token_issuer_"].Single());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("scProductId", StringComparison.OrdinalIgnoreCase)).Value, DispatcherMessage.ApiOptions[ConstVariables.ScProductId]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("scApiKey", StringComparison.OrdinalIgnoreCase)).Value, DispatcherMessage.ApiOptions[ConstVariables.ScApiKey]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("bankCode", StringComparison.OrdinalIgnoreCase)).Value, DispatcherMessage.ApiOptions[ConstVariables.BankCode]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("responseType", StringComparison.OrdinalIgnoreCase)).Value, DispatcherMessage.ApiOptions[ConstVariables.ResponseType]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("billId", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.BillId);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("branchCode", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.BankBranchCode);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("paymentId", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.PaymentId);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("terminalCode", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.PaymentDeviceTypeId);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("paymentDate", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.PaymentDate);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("refCode", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.ConsistencyCode);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("receivedDate", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.ReceivedDate);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("price", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.Amount);

        }

        [Theory]
        [MemberData(nameof(TransactionId.InvalidModel), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInvalidTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(Amount.InvalidModel), MemberType = typeof(Amount))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BankBranchCode.InvalidModel), MemberType = typeof(BankBranchCode))]
        public async Task MediateInFlow_GenerateInvalidBankBranchCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BillId.InvalidModel), MemberType = typeof(BillId))]
        public async Task MediateInFlow_GenerateInvalidBillId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(ConsistencyCode.InvalidModel), MemberType = typeof(ConsistencyCode))]
        public async Task MediateInFlow_GenerateInvalidConsistencyCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(PaymentDate.InvalidModel), MemberType = typeof(PaymentDate))]
        public async Task MediateInFlow_GenerateInvalidPaymentDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(PaymentDeviceTypeId.InvalidModel), MemberType = typeof(PaymentDeviceTypeId))]
        public async Task MediateInFlow_GenerateInvalidPaymentDeviceTypeId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(PaymentId.InvalidModel), MemberType = typeof(PaymentId))]
        public async Task MediateInFlow_GenerateInvalidPaymentId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(ReceivedDate.InvalidModel), MemberType = typeof(ReceivedDate))]
        public async Task MediateInFlow_GenerateInvalidReceivedDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[ConstVariables.Token] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[ConstVariables.ScProductId] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[ConstVariables.ScApiKey] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[ConstVariables.BankCode] = RandomGenerator.StringMaker.Get(5); 
            DispatcherMessage.ApiOptions[ConstVariables.ResponseType] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[ConstVariables.TokenIssuer] = RandomGenerator.StringMaker.Get(5);

        }
    }
}
