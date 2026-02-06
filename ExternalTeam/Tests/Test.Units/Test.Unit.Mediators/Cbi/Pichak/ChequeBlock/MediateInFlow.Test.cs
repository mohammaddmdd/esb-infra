using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Pichak.ChequeBlock.Builders;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeBlock
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pichak.ChequeBlock.Mediator>
    {
        #region PrivateFields

        private readonly RequestHeaderBuilder _requestHeaderBuilder;

        #endregion       

        #region Constructors

        public MediateInFlowTest()
        {
            _requestHeaderBuilder = new RequestHeaderBuilder();
        }

        #endregion            

        [Theory]
        [MemberData(nameof(RequestModelBuilder.InFlowInvalidData), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidData_ThrowsException(InputTest inputTest)
        {
            try
            {
                _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                //Assert.Contains(actual.ErrorList, e => inputTest.RsCode.Contains(e.Code));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
    }
}
