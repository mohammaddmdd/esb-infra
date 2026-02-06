using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Options;
//using Test.Unit.Mediators.Pod.Ipg.CalculateInstallmentByPlan.Builders.ResponseModelBuilders;
using Test.Unit.Mediators.Pod.Ipg.CalculateInstallmentByPlan.Builders.RequestModelBuilders;
using System.Collections.Generic;
namespace Test.Unit.Mediators.Pod.Ipg.CalculateInstallmentByPlan
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Mediator>
    {

        [Theory]
        [MemberData(nameof(ContractId.InvalidModel), MemberType = typeof(ContractId))]
        public async Task MediateInFlow_GenerateInvalidContractId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(Id.InvalidModel), MemberType = typeof(Id))]
        public async Task MediateInFlow_GenerateInvalidId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(TotalAmount.InvalidModel), MemberType = typeof(TotalAmount))]
        public async Task MediateInFlow_GenerateInvalidTotalAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];
            DispatcherMessage.StaticValues["PodIpgTokenIssuer"] = "1";
            //
            //
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            //
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            //
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);

            Assert.Contains("id", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("totalAmount", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("contractId", DispatcherMessage.EndPointModel.QueryStrings.Keys);
        }
    }
}