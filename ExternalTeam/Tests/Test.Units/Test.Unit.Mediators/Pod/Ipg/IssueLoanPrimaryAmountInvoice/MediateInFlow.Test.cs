using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Ipg.IssueLoanPrimaryAmountInvoice.Builders.RequestModelBuilder;
using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Test.Unit.Mediators.Pod.Ipg.IssueLoanPrimaryAmountInvoice
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Mediator>
    {

        [Theory]
        [MemberData(nameof(SubjectInvoiceId.InvalidModel), MemberType = typeof(SubjectInvoiceId))]
        public async Task MediateInFlow_GenerateInvalidSubjectInvoiceId_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(PrimaryAmount.InvalidModel), MemberType = typeof(PrimaryAmount))]
        public async Task MediateInFlow_GenerateInvalidPrimaryAmount_ThrowsException(InputTest inputTest)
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
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("subjectInvoiceId", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("primaryAmount", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("contractId", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }
    }
}
