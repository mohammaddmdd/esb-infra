using Xunit;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using System.Collections.Generic;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Shared;

namespace MediatorTests.Public.SamaCheque.SetRule14LetterInfo
{
    public class FlowTest 
    {
        public class InflowTest: MediatorInitializer<Mediator.Ex.SamaCheque.SetRule14LetterInfo.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.Ex.SamaCheque.SetRule14LetterInfo.Mediator>
        {

            [Fact]
            public async Task Mediator_ValidData_SuccessOutFlowInSamaCheque()
            {
                DispatcherMessage.EndPointResponse = GetSuccessResponse();

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.NotNull(result.ResultData);
                Assert.True(result.IsSuccess);
                Assert.Equal((int)RsCodeType.SuccessResult, result.RsCode);
                Assert.Null(result.ErrorList);
            }


            [Fact]
            public async Task Mediator_InValidData_FailedOutFlowInSamaCheque()
            {
                DispatcherMessage.EndPointResponse = GetUnsuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);


                Assert.NotNull(result);
                Assert.NotNull(result.ResultData);
                Assert.False(result.IsSuccess);
                Assert.Equal((int)RsCodeType.ChequeNotFound, result.RsCode);
                Assert.Null(result.ErrorList);
            }

            #region

            private string GetSuccessResponse()
            {
                return
                    @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""><s:Body><SetRule14LetterInfoResponse xmlns=""http://tempuri.org/""><SetRule14LetterInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance""><a:ErrorList/><a:IsValid>true</a:IsValid><a:RequestDateTime>2021-08-17T18:03:21.4717397+04:30</a:RequestDateTime><a:RequestInfo>9151711128</a:RequestInfo><a:ReturnValue>true</a:ReturnValue></SetRule14LetterInfoResult></SetRule14LetterInfoResponse></s:Body></s:Envelope>";
            }
            private string GetUnsuccessResponse()
            {
                //return
                //   @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""><s:Body><SetRule14LetterInfoResponse xmlns=""http://tempuri.org/""><SetRule14LetterInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance""><a:ErrorList><a:Error><a:ErrorCode>chq451</a:ErrorCode><a:Field/></a:Error></a:ErrorList><a:IsValid>false</a:IsValid><a:RequestDateTime>2021-08-17T18:04:06.0656045+04:30</a:RequestDateTime><a:RequestInfo>9151711128</a:RequestInfo><a:ReturnValue>false</a:ReturnValue></SetRule14LetterInfoResult></SetRule14LetterInfoResponse></s:Body></s:Envelope>";
                return
                    @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""><s:Body><SetRule14LetterInfoResponse xmlns=""http://tempuri.org/""><SetRule14LetterInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance""><a:ErrorList><a:Error><a:ErrorCode>chq451</a:ErrorCode><a:Field/></a:Error></a:ErrorList><a:IsValid>false</a:IsValid><a:RequestDateTime>2021-08-17T18:04:06.0656045+04:30</a:RequestDateTime><a:RequestInfo>9151711128</a:RequestInfo><a:ReturnValue>false</a:ReturnValue></SetRule14LetterInfoResult></SetRule14LetterInfoResponse></s:Body></s:Envelope>";
            }

            #endregion
        }

    }
}
