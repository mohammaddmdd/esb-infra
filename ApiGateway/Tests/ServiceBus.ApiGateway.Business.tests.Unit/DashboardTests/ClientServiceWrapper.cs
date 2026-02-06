using ServiceBus.ApiGateway.Business.Dashboard;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using AutoMapper;
using System.Collections.Generic;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;

namespace ServiceBus.ApiGateway.Business.tests.Unit.DashboardTests
{
    public class ClientServiceWrapper : ClientService
    {
        public bool SaveChangesIsCalled { get; private set; }
        public Client Client { get; set; }
        public List<ClientIp> ClientIps { get; set; }
        
        public ClientServiceWrapper(BaseContext context, IClientExceptionFactory clientExceptionFactory,
                                    IDashboardCacheService cacheService, IMapper mapper) 
            : base(context, clientExceptionFactory, cacheService, mapper) 
        {
            SaveChangesIsCalled = false;
            InitClientAndIps(ValidValues.DbId, new List<string> { ValidValues.Ip , ValidValues.Ip2 });
        }


        protected override async Task<Client> FetchClient(int clientId)
        {
            return Client;
        }

        protected override Task SaveChanges()
        {
            SaveChangesIsCalled = true;
            return Task.CompletedTask;
        }

        public void InitClientAndIpsWithDefaults(int clientId, List<string> ips)
        {
            InitClientAndIps(clientId, ips);
        }

        private void InitClientAndIps(int clientId, List<string> ips) 
        {
            ClientIps = new List<ClientIp>();
            for (int i = 0; i< ips.Count; i++)
                ClientIps.Add(new ClientIp() { Id = i+1, ClientId = clientId, IpAddress = ips[i] });
                

            Client = new Client() { Id = clientId, ClientIps = ClientIps };
        }
    }
}
