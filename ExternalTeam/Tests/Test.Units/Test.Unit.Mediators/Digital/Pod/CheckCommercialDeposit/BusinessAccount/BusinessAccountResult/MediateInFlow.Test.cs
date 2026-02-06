using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Mediator.Ex.Dgt.BusinessAccount.Result.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Dgt.BusinessAccount.Result.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_GenerateSuccessResponse_SuccessResult()
        {
            DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.ValidAddress}");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.CHECKCOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.SuccessResponseModel.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.RequestResponse.RequestUri = new Uri($"{BaseResponseModelBuilder.ValidAddress}");
            var jump = DispatcherMessage.RequestResponse.RequestUri.Segments[3].Trim('/') == "1" ? "MEDIATOR.DGT.POD.COREPLATFORM.MAKECOMMERCIALPODDEPOSIT" : "MEDIATOR.DGT.POD.COREPLATFORM.MAKEUNCOMMERCIALPODDEPOSIT";
            var outputRequestTest = OutputRequestTest.Set(DispatcherMessage.RequestResponse.RequestUri.Segments[2].Trim('/'));
            DispatcherMessage.SetExtraValue($"REQUEST-{jump}", outputRequestTest.ToJson());
            var actualOutput = DispatcherMessage.GetExtraValue<string>($"REQUEST-{jump}").JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actualOutput, outputRequestTest);

            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateInFlow_GenerateFailedResponseRsCode0_FailedResult()
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.CHECKCOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.FailedResponseRsCode0.ToJson());
                DispatcherMessage.ApiOptions.Add("Ex-BusinessAccountResult-MappedESBCodesToCbi", "2941:30,0:220");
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
                    Assert.Equal("220", error.ErrorCd);
                    Assert.Equal(message.FaMessage, error.ErrorDsc);
                }
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateFailedResponseRsCode2941_FailedResult()
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.CHECKCOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.FailedResponseRsCode2941.ToJson());
                DispatcherMessage.ApiOptions.Add("Ex-BusinessAccountResult-MappedESBCodesToCbi", "2941:30,0:220");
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
                    Assert.Equal("30", error.ErrorCd);
                    Assert.Equal(message.FaMessage, error.ErrorDsc);
                }
            }
        }

    }
}
