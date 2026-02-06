using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.GroupPaymentInquiryTransaction.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { "In-Core-GetTrxInfoConnectionName", RandomGenerator.StringMaker.Get() },
                { "In-Core-GetTrxInfoTimeOutCommand", RandomGenerator.StringMaker.Get() },
                { "In-Core-GetTrxInfoMaxRetryCount", RandomGenerator.StringMaker.Get() },
                { "In-Core-GetTrxInfoUseSingletonConnection", RandomGenerator.BoolMaker.Get().ToString() },
                { "In-Core-GetTrxInfoDbKind", "Sql" }
            };
            DispatcherMessage.RequestId = RandomGenerator.StringMaker.Get();
        }

        [Theory]
        [MemberData(nameof(TransactionId.InvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_InvalidTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.DbRequest);
            Assert.NotEmpty(DispatcherMessage.DbRequest.RequestId);
            Assert.NotEmpty(DispatcherMessage.DbRequest.CommandText);
            Assert.NotNull(DispatcherMessage.DbRequest.Parameters);
            var actual = DispatcherMessage.DbRequest;

            Assert.Equal(DispatcherMessage.ApiOptions["In-Core-GetTrxInfoConnectionName"].ToLower(), actual.ConnectionName);
            Assert.Equal(DispatcherMessage.ApiOptions["In-Core-GetTrxInfoTimeOutCommand"].ToSafeInt(), actual.TimeOut);
            Assert.Equal(DispatcherMessage.ApiOptions["In-Core-GetTrxInfoMaxRetryCount"].ToSafeInt(), actual.MaxRetryCount);
            Assert.Equal(DispatcherMessage.ApiOptions["In-Core-GetTrxInfoDbKind"].ToLower(), actual.DbKind);
            Assert.Equal(DispatcherMessage.ApiOptions["In-Core-GetTrxInfoUseSingletonConnection"], actual.UseSingletonConnection.ToSafeString());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionId"), actual.Parameters.FirstOrDefault().Value);
            Assert.Equal(DispatcherMessage.RequestId, actual.RequestId);
        }


    }
}
