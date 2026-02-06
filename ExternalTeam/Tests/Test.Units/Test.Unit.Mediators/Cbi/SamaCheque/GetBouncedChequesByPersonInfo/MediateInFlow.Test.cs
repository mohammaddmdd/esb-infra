using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Shared;
using Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(PersonInfoProperty.InvalidModel), MemberType = typeof(PersonInfoProperty))]
        public async Task MediateInFlow_GenerateInvalidPersonInfo_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(PersonTypeProperty.InvalidModel), MemberType = typeof(PersonTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidPersonType_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(NationalIdProperty.InvalidModel), MemberType = typeof(NationalIdProperty))]
        public async Task MediateInFlow_GenerateInvalidNationalId_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestInfoProperty.InvalidModel), MemberType = typeof(RequestInfoProperty))]
        public async Task MediateInFlow_GenerateInvalidRequestInfo_ThrowsException(InputTest inputTest)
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
            SetApiOptions(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(DispatcherMessage.ContentType, GetBouncedConsts.XmlContentType);

        }


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessString), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateSuccessString_SuccessInflow(string input)
        {
            SetApiOptions(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(DispatcherMessage.ContentType, GetBouncedConsts.XmlContentType);
        }
        private void SetApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add(GetBouncedConsts.Username, SystemSettings.RequestManagerOptions.MediatorOptions[GetBouncedConsts.Username]);
            dispatcherMessage.ApiOptions.Add(GetBouncedConsts.Password, SystemSettings.RequestManagerOptions.MediatorOptions[GetBouncedConsts.Password]);
        }
    }
}
