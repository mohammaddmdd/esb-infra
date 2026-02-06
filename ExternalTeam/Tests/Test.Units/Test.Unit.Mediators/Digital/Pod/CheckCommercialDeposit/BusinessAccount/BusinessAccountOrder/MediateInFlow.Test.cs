using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Dgt.BusinessAccount.Order.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountOrder.Models;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountOrder.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountOrder
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Dgt.BusinessAccount.Order.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_GenerateInvalidIbanLessThan26_ThrowsException()
        {
            try
            {
                DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.InvalidIbanLessThan26}");
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV12.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.True(actual.HasError);
                Assert.False(actual.ReturnValue);
                Assert.NotEmpty(actual.Errors);
                foreach (var error in actual.Errors)
                {
                    Assert.Equal("11", error.ErrorCd);
                    Assert.Equal("ShebaID", error.ErrorDsc);
                }
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidIbanMoreThan26_ThrowsException()
        {
            try
            {
                DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.InvalidIbanMoreThan26}");
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV12.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.True(actual.HasError);
                Assert.False(actual.ReturnValue);
                Assert.NotEmpty(actual.Errors);
                foreach (var error in actual.Errors)
                {
                    Assert.Equal("11", error.ErrorCd);
                    Assert.Equal("ShebaID", error.ErrorDsc);
                }
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidEmptyIban_ThrowsException()
        {
            try
            {
                DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.InvalidEmptyIban}");
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV12.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.True(actual.HasError);
                Assert.False(actual.ReturnValue);
                Assert.NotEmpty(actual.Errors);
                foreach (var error in actual.Errors)
                {
                    Assert.Equal("30", error.ErrorCd);
                    Assert.Equal("ShebaID", error.ErrorDsc);
                }
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidBusinessStatus_ThrowsException()
        {
            try
            {
                DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.InvalidBusinessStatus}");
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV12.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.True(actual.HasError);
                Assert.False(actual.ReturnValue);
                Assert.NotEmpty(actual.Errors);
                foreach (var error in actual.Errors)
                {
                    Assert.Equal("11", error.ErrorCd);
                    Assert.Equal("BusinessStatus", error.ErrorDsc);
                }
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidEmptyBusinessStatus_ThrowsException()
        {
            try
            {
                DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.InvalidEmptyBusinessStatus}");
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV12.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.True(actual.HasError);
                Assert.False(actual.ReturnValue);
                Assert.NotEmpty(actual.Errors);
                foreach (var error in actual.Errors)
                {
                    var message = await RequestManager.GetThirdPartyResultMessages("CbiBusinessAccount", error.ErrorCd);
                    Assert.Equal("300", error.ErrorCd);
                    Assert.Equal(message.FaMessage, error.ErrorDsc);
                }
            }
        }

        [Fact]
        public async Task MediateInFlow_ValidAddress_SuccessResult()
        {

            DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.ValidAddress}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var inputRequestTest = InputRequestTest.Set(DispatcherMessage.RequestResponse.RequestUri.Segments);
            var outputRequestTest = OutputRequestTest.Set(inputRequestTest);
            var actualOutput = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.CHECKCOMMERCIALPODDEPOSIT").JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actualOutput, outputRequestTest);
            Assert.Empty(compareResult);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.CHECKCOMMERCIALPODDEPOSIT"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

        }
    }
}
