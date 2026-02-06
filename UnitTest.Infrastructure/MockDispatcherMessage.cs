using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace UnitTest.Infrastructure
{
    public class MockDispatcherMessage : DispatcherMessage
    {

        public MockDispatcherMessage()
        {

        }

        public static DispatcherMessage Initialize()
        {
            var requestManager = new MockRequestManager();
            var redirectContext = new RedirectContext
            {
                RequestResponse = new RequestResponseModel
                {
                    Client =new ClientModel
                    {
                        Id = 5163,
                        OrganizationCodes = new List<string> {"1000"},
                        ApiKey = "<RSAKeyValue><Modulus>mockmock</Modulus>"
                    },
                    Module = new ModuleModel
                    {
                        RequestModuleApi = new ModuleApiModel()
                        {
                            ExecuteMode = 1,
                            ModuleApiSteps = new List<ModuleApiStepModel>()
                        }
                    },
                    RequestSenderIp ="127.0.0.1",
                    SubscriptionApi=new SubscriptionApiModel
                    {
                        EndPoints = new List<EndPointModel>()
                    }, ContentType= "application/json"
                }
            };
            
            var dispatcher = new DispatcherMessage(redirectContext, requestManager);

            return dispatcher; 
        }

    }

}
