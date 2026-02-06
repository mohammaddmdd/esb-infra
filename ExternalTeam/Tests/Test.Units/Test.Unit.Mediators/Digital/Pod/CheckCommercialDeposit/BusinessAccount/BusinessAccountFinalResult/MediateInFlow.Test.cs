using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Dgt.BusinessAccount.FinalResult.Models;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountFinalResult.Models;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountFinalResult.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountFinalResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Dgt.BusinessAccount.FinalResult.Mediator>
    {      
        [Fact]
        public async Task MediateInFlow_GenerateSuccessResponse_CmmercialSuccessResult()
        {            
            var successTest = BaseResponseModelBuilder.SuccessResponseModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.MAKECOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.SuccessResponseModel.ToJson());
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Set(successTest.IsSuccess,false);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateInFlow_GenerateSuccessResponse_UnCmmercialSuccessResult()
        {
            var successTest = BaseResponseModelBuilder.SuccessResponseModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.MAKEUNCOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.SuccessResponseModel.ToJson());
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = ResultTest.Set(successTest.IsSuccess, false);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateInFlow_GenerateFailedResponseRsCode0_CmmercialFailedResult()
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.MAKECOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.FailedResponseRsCode0.ToJson());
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
        public async Task MediateInFlow_GenerateFailedResponseRsCode0_UnCmmercialFailedResult()
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.MAKEUNCOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.FailedResponseRsCode0.ToJson());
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
        public async Task MediateInFlow_GenerateFailedResponseRsCode2941_CmmercialFailedResult()
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.MAKECOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.FailedResponseRsCode2941.ToJson());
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

        [Fact]
        public async Task MediateInFlow_GenerateFailedResponseRsCode2941_UnCmmercialFailedResult()
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.MAKEUNCOMMERCIALPODDEPOSIT", BaseResponseModelBuilder.FailedResponseRsCode2941.ToJson());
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
