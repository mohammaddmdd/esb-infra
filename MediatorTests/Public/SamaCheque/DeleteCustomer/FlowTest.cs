using Xunit;
using System;
using System.Text;
using SharedLibrary_Temp;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using System.Collections.Generic;
using Mediator.Ex.SamaCheque.DeleteCustomer.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.SamaCheque.DeleteCustomer
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.DeleteCustomer.Mediator>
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

        [Theory]
        [MemberData(nameof(DataGenerator.ValidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_ValidData_SuccessBySamaCheque(InputRequest inputReq)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = GetSuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Theory]
        [MemberData(nameof(DataGenerator.InvalidInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InValidData_FailedBySamaCheque(InputRequest inputReq)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = GetUnsuccessResponse();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        #region

        private string GetSuccessResponse()
        {
            var successResponse =
                @"<s:Envelope
	                xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	                <s:Body>
		                <DeleteCustomerResponse
			                xmlns=""http://tempuri.org/"">
			                <DeleteCustomerResult
				                xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				                xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				                <a:ErrorList/>
				                <a:IsValid>true</a:IsValid>
				                <a:RequestDateTime>2021-07-12T16:03:33.229011+04:30</a:RequestDateTime>
				                <a:RequestInfo>9151711128</a:RequestInfo>
				                <a:ReturnValue>true</a:ReturnValue>
			                </DeleteCustomerResult>
		                </DeleteCustomerResponse>
	                </s:Body>
                </s:Envelope>";
            return successResponse;
        }
        private string GetUnsuccessResponse()
        {
            var successResponse =
                @"<s:Envelope
	                xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	                <s:Body>
		                <DeleteCustomerResponse
			                xmlns=""http://tempuri.org/"">
			                <DeleteCustomerResult
				                xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				                xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				                <a:ErrorList>
					                <a:Error>
						                <a:ErrorCode>chq417</a:ErrorCode>
						                <a:Field>CustomerType</a:Field>
					                </a:Error>
					                <a:Error>
						                <a:ErrorCode>chq404</a:ErrorCode>
						                <a:Field>PersonType</a:Field>
					                </a:Error>
					                <a:Error>
						                <a:ErrorCode>chq401</a:ErrorCode>
						                <a:Field>ShahabId</a:Field>
					                </a:Error>
				                </a:ErrorList>
				                <a:IsValid>false</a:IsValid>
				                <a:RequestDateTime>2021-07-11T07:49:42.9319611+04:30</a:RequestDateTime>
				                <a:RequestInfo>11</a:RequestInfo>
				                <a:ReturnValue>false</a:ReturnValue>
			                </DeleteCustomerResult>
		                </DeleteCustomerResponse>
	                </s:Body>
                </s:Envelope>";
            return successResponse;
        }

        #endregion
    }
}
