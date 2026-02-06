using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.RequestModelBuilder.Properties;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using System.Text;
using System;
using Test.Unit.Shared.Resources;
using System.Linq;
using Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService
{
    public class MediateInFlow:MediatorInitializer<Mediator.Ex.IntelligentQManaging.USSDService.Mediator>
    {
        [Theory]
        [MemberData(nameof(PhoneNumber.InvalidMode), MemberType = typeof(PhoneNumber))]
        public async Task MediateInflow_GenerateInvalidPhoneNumber_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Branch.InvalidMode), MemberType = typeof(Branch))]
        public async Task MediateInflow_GenerateInvalidBranch_ThrowsException(InputTest inputTest)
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
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.IsSuccessStatusCode);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);            
        }
    }
}
