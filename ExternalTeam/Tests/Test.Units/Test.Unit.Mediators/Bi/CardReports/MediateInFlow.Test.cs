using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Bi.CardReports.Shared;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Bi.CardReports.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Bi.CardReports.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Bi.CardReports
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Bi.CardReports.Mediator>
    {
        [Theory]
        [MemberData(nameof(DateFrom.InvalidModel), MemberType = typeof(DateFrom))]
        public async Task MediateInFlow_GenerateInvalidDateFrom_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(DateTo.InvalidModel), MemberType = typeof(DateTo))]
        public async Task MediateInFlow_GenerateInvalidToDate_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(ActionProperty.InvalidModel), MemberType = typeof(ActionProperty))]
        public async Task MediateInFlow_GenerateInvalidAction_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(CardNumber.InvalidModel), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_GenerateInvalidCardNumber_ThrowsException(InputTest inputTest)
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
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            DispatcherMessage.StaticValues.Add(CardReportConsts.ApiOptionsActionsKey, "CardReportsAction-1013:d777e761-f937-4816-bc18-5395d2ae2d36,CardReportsAction-1005:2127b51c-fcd0-4c31-9968-8dbb142bf11e,CardReportsAction-1002:f1750142-19cf-4390-b53f-8869c913f98f,CardReportsAction-1011:674accf0-78d1-4a5d-99a8-227ec518c968,CardReportsAction-1001:bf5ed650-0cd2-40bc-8604-5ad0fa5ea257");
            DispatcherMessage.ApiOptions.Add(CardReportConsts.CardReprtToken, RandomGenerator.StringMaker.GetNumeric(15));
            DispatcherMessage.EndPointModel.EndPointUri = Faker.Internet.Url();            
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);            
        }
    }
}
