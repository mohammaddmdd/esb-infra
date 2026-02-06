using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayah.ChangeAccountState
{
    public class FlowTest : MediatorInitializer<Mediator.Sayah.ChangeAccountState.Mediator>
    {

        [Fact]
        public async Task Mediator_ValidData_success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                    ""Account"":{
		                                    ""BankCode"":""57"",
		                                    ""ShobeCode"":""02026"",
		                                    ""FollowCode"":""2001099700411454"",
		                                    ""ShebaId"":""IR750570020280012854487101"",
		                                    ""AccountCode"":""1"",
		                                    ""AccountNature"":""2"",
		                                    ""DepositType"":""1"",
                                            ""AccountType"":""04"",
		                                    ""ArzCode"":""IRR"",
		                                    ""AccountState"":""01"",
		                                    ""OpenDate"":""13950810"",
		                                    ""WithdrawalDeviceType"":""2"",
		                                    ""SamatId"":"""",
		                                    ""ChangeDate"":""13991112""}}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                       <s:Body>
                                                          <ChangeAccountStateResponse xmlns=""http://tempuri.org/"">
                                                             <ChangeAccountStateResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                <a:Errors/>
                                                                <a:HasError>false</a:HasError>
                                                                <a:ReturnValue>true</a:ReturnValue>
                                                             </ChangeAccountStateResult>
                                                          </ChangeAccountStateResponse>
                                                       </s:Body>
                                                    </s:Envelope>";


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_InvalidData_UnsuccessWithoutErrorList()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                    ""Account"":{
		                                    ""BankCode"":""57"",
		                                    ""ShobeCode"":""02026"",
		                                    ""FollowCode"":""2001099700411454"",
		                                    ""ShebaId"":""IR750570020280012854487101"",
		                                    ""AccountCode"":""1"",
		                                    ""AccountNature"":""2"",
                                            ""AccountType"":""04"",
		                                    ""DepositType"":""1"",
		                                    ""ArzCode"":""IRR"",
		                                    ""AccountState"":""01"",
		                                    ""OpenDate"":""13950810"",
		                                    ""WithdrawalDeviceType"":""2"",
		                                    ""SamatId"":"""",
		                                    ""ChangeDate"":""13991112""}}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse =
                @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <s:Body>
                      <ChangeAccountStateResponse xmlns=""http://tempuri.org/"">
                         <ChangeAccountStateResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                            <a:Errors>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>AccountState</a:ErrorDsc>
                               </a:Error>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>ChangeDate</a:ErrorDsc>
                               </a:Error>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>SamatId</a:ErrorDsc>
                               </a:Error>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>WithdrawalDeviceType</a:ErrorDsc>
                               </a:Error>
                            </a:Errors>
                            <a:HasError>true</a:HasError>
                            <a:ReturnValue>false</a:ReturnValue>
                         </ChangeAccountStateResult>
                      </ChangeAccountStateResponse>
                   </s:Body>
                </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_UnsuccessWithErrorList()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("ErrorList", new string[] { "true" });
            
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                    ""Account"":{
		                                    ""BankCode"":""57"",
		                                    ""ShobeCode"":""02026"",
		                                    ""FollowCode"":""2001099700411454"",
		                                    ""ShebaId"":""IR750570020280012854487101"",
		                                    ""AccountCode"":""1"",
		                                    ""AccountNature"":""2"",
                                            ""AccountType"":""04"",
		                                    ""DepositType"":""1"",
		                                    ""ArzCode"":""IRR"",
		                                    ""AccountState"":""01"",
		                                    ""OpenDate"":""13950810"",
		                                    ""WithdrawalDeviceType"":""2"",
		                                    ""SamatId"":"""",
		                                    ""ChangeDate"":""13991112""}}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse =
                @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <s:Body>
                      <ChangeAccountStateResponse xmlns=""http://tempuri.org/"">
                         <ChangeAccountStateResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                            <a:Errors>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>AccountState</a:ErrorDsc>
                               </a:Error>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>ChangeDate</a:ErrorDsc>
                               </a:Error>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>SamatId</a:ErrorDsc>
                               </a:Error>
                               <a:Error>
                                  <a:ErrorCd>11</a:ErrorCd>
                                  <a:ErrorDsc>WithdrawalDeviceType</a:ErrorDsc>
                               </a:Error>
                            </a:Errors>
                            <a:HasError>true</a:HasError>
                            <a:ReturnValue>false</a:ReturnValue>
                         </ChangeAccountStateResult>
                      </ChangeAccountStateResponse>
                   </s:Body>
                </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ErrorList :[{", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


    }
}
