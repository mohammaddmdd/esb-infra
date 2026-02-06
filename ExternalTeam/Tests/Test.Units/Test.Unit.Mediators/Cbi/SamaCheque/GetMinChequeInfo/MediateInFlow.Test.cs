using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Builders.RequestModelBuilder;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.SamaCheque.GetMinChequeInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(RequestInfo.InvalidModel), MemberType = typeof(RequestInfo))]
        public async Task MediateInFlow_GenerateInvalidRequestInfo_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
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
        [MemberData(nameof(IdCheque.InvalidModel), MemberType = typeof(IdCheque))]
        public async Task MediateInFlow_GenerateInvalidIdCheque_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successful(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions.Add("SamachequeUserName", RandomGenerator.StringMaker.Get(6));
            DispatcherMessage.ApiOptions.Add("SamachequePassword", RandomGenerator.StringMaker.Get(6));

            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var auth = $"Basic {Convert.ToBase64String($"{DispatcherMessage.ApiOptions["SamachequeUserName"]}:{DispatcherMessage.ApiOptions["SamachequePassword"]}".ConvertToBytes())}";
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);

            DispatcherMessage.RequestHeaders.TryGetValue("Authorization", out var actualAuth);
            Assert.Equal(auth, actualAuth.First());

            DispatcherMessage.RequestHeaders.TryGetValue("SOAPAction", out var actualSoapAction);
            Assert.Equal("http://tempuri.org/IChequeService/GetMinimumChequeInfoByIdCheque", actualSoapAction.First());


            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            var actualOutput=DispatcherMessage.SecondaryBodyBytes.ConvertToString().LoadXml();
            var expectedOutput=OutputRequestTest.Create(inputRequest).LoadXml();
            Assert.Equal(expectedOutput.GetXmlPropValue("requestInfo"), actualOutput.GetXmlPropValue("requestInfo"));
            Assert.Equal(expectedOutput.GetXmlPropValue("IdCheque"), actualOutput.GetXmlPropValue("IdCheque"));
        }
    }
}
