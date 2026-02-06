using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Infrastructure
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
                    Client = new ClientModel
                    {
                        Id = 5163,
                        OrganizationCodes = new List<string> { "1000" },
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
                    RequestSenderIp = "127.0.0.1",
                    SubscriptionApi = new SubscriptionApiModel
                    {
                        EndPoints = new List<EndPointModel>()
                    },
                    ContentType = "application/json",
                    RequestHeaders = new Dictionary<string, string[]>()
                }
            };

            var dispatcher = new DispatcherMessage(redirectContext, requestManager);

            dispatcher.MediadtorEndPoints = new List<string>() { "" };
            dispatcher.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            dispatcher.MediatorNamespaces = new List<string>() { "" };
            dispatcher.MediatorRegexs = new List<List<MediatorRegexSmallModel>>();
            dispatcher.ModuleApiRegexs = new List<ModuleApiRegexSmallModel>();
            dispatcher.RequestZones = new List<ServiceBus.ApiGateway.Core.Business.Models.QueueExecutorZone>();
            dispatcher.RequestHeaders = new Dictionary<string, string[]>();
            dispatcher.Transactions = new CustomList<ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction>();
            return dispatcher;
        }

    }

}
