using Xunit;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using System.Collections.Generic;
using ServiceBus.ApiGateway.BTM.Helpers;
using Mediator.Ex.Sahand.TokenChangeStatus.Shared;
using Mediator.Ex.Sahand.TokenChangeStatus.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Sahand.TokenChangeStatus
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Sahand.TokenChangeStatus.Mediator>
    {
        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ThrowException(InputRequest inputRequest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToSafeJson());
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_SuccessTokenChangeStatus()
        {
            DispatcherMessage.SetExtraValue(TokenChangeStatusConsts.Trace, 1245678);
            DispatcherMessage.EndPointResponse = GetSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.ResultData);
            Assert.Equal((int)RsCodeType.SuccessResult , result.RsCode);
            Assert.Null(result.ErrorList);
        }


        [Fact]
        public async Task Mediator_InValidData_UnSuccessTokenChangeStatus()
        {
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.SetExtraValue(TokenChangeStatusConsts.Trace, 1245678);
            DispatcherMessage.EndPointResponse = GetUnsuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Equal((int)RsCodeType.OperationFailedProblem , result.RsCode);
            Assert.NotNull(result.ErrorList);
            Assert.NotNull(result.ResultData);

        }

        #region private methods


        private string GetSuccessResponse()
        {
            var response = new SuccessResponseModel
            {
                Description = "Success Response",
                Status = 0,
                Result = new SuccessResult
                {
                    Trace = 12345,
                    TokenUniqueReference = "change status",
                    TokenRequestorId = 12345678900,
                    CorrelationId = "test12346"
                }
            }.ToJson();
            return response;
        }
        private string GetUnsuccessResponse()
        {
            var response = new UnSuccessResponseModel
            {
                Description = "unSuccess Response",
                Status = 400,
                Result = new List<UnSuccessResult>
                {
                    new UnSuccessResult
                    {
                        Code="DUPLICATE",
                        Description="DUPLICATE TokenRequestorId",
                        Param="TokenRequestorId",
                        //Values=new [],
                    }
                }

            }.ToJson();
            return response;
        }

        #endregion
    }
}
