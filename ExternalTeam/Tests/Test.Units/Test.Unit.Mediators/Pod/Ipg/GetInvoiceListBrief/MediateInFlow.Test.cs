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
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Shared;
using Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief.Builders.RequestModelBuilders.Properties;

namespace Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodIpg.GetInvoiceListBrief.Mediator>
    {
        [Theory]
        [MemberData(nameof(Offset.InvalidModel), MemberType = typeof(Offset))]
        public async Task MediateInFlow_GenerateInvalidOffsetFirstidLastId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.RequiredFieldsAreNotEnough.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(FromDate.InvalidModel), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateInvalidFromDate_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Size.InvalidModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_GenerateInvalidSize_ThrowsException(InputTest inputTest)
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

            DispatcherMessage.ApiOptions.Add(InvoiceBriefConst.PodIpgToken, SystemSettings.RequestManagerOptions.MediatorOptions[InvoiceBriefConst.PodIpgToken]);
            DispatcherMessage.StaticValues[InvoiceBriefConst.PodIpgTokenIssuer] = "1";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.ValidInputRequestString), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GetString_Success(string inputString)
        {

            DispatcherMessage.ApiOptions.Add(InvoiceBriefConst.PodIpgToken, SystemSettings.RequestManagerOptions.MediatorOptions[InvoiceBriefConst.PodIpgToken]);
            DispatcherMessage.StaticValues[InvoiceBriefConst.PodIpgTokenIssuer] = "1";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputString);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal(DispatcherMessage.ContentType, InvoiceBriefConst.TextPlainContentType);
        }
    }
}
