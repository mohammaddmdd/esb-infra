using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Builders.RequestModelBuilder;
using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Mediator.Shaparak.TransactionInquirySyncAcquirer.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer
{
    public class MediateInFlow : MediatorInitializer<Mediator.Shaparak.TransactionInquirySyncAcquirer.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add("Ex-HubShaparak-Username", RandomGenerator.StringMaker.Get(5));
            DispatcherMessage.ApiOptions.Add("Ex-HubShaparak-Password", RandomGenerator.StringMaker.Get(5));
        }

        #region InvalidScenarios

        [Theory]
        [MemberData(nameof(ShaparakTIDInput.InvalidData), MemberType = typeof(ShaparakTIDInput))]
        public async Task MediateInFlow_GenerateInvalidShaparakTIDInput_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(TransactionIdInput.InvalidData), MemberType = typeof(TransactionIdInput))]
        public async Task MediateInFlow_GenerateInvalidTransactionIdInput_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        [Theory]
        [MemberData(nameof(RegistrationDateInput.InvalidData), MemberType = typeof(RegistrationDateInput))]
        public async Task MediateInFlow_GenerateInvalidRegistrationDateInput_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        #endregion

        #region ValidScenarios

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await AssertValidRequest(inputTest);

        #endregion

        #region PrivateMethods

        private async Task GenerateException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponseWithValue>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task AssertValidRequest(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var auth = $"{DispatcherMessage.ApiOptions["Ex-HubShaparak-Username"]}:{DispatcherMessage.ApiOptions["Ex-HubShaparak-Password"]}";
            string expectedAuthBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.Equal(expectedAuthBasic, DispatcherMessage.RequestHeaders.GetValueOrDefault("Authorization").First());

            var expectedOutputRequest = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);

            Assert.Empty(compareResult);
        }

        #endregion
    }
}
