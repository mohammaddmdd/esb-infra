using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RoutingTest.FixtureSetup
{
    internal class DbContextProviderProvider
    {
        internal static BaseContext CreateAndSetup()
        {
            var dbContext = InMemoryDbContextProvider.createMock();
            var module = new Module
            {
                Id = 1,
                IsActive = true,
                ModuleType = 0,
                ModuleSection = "ApiCache-New",
                Name = "ApiCache-New",
                AuthenticationSchema = "Mediator.Authentication.NoAuth",
                ESBConnectionType = ESBConnectionType.PassThrough,
                ModuleApis = new List<ModuleApi>
                {
                    new ModuleApi
                    {
                         Id = 25579,
                         ApiUrl = "/GetCustomerDeposits",
                         IsActive = true,
                         MethodType = HttpMethodType.Post,
                         ApiName = "GetCustomerDeposits",
                         MediatorNamespace = "Mediator.Core.GetCustomerDeposits",
                         IrreversibleMediator = string.Empty,
                         RequestTimeout = 2,
                         ExecuteMode = 1,
                         SkipFailedReverse = false,
                         EnableCaching = true,
                         CacheValidResponse = "RsCode",
                         CacheExpireTime = "1H",
                         CacheId = "5e4aa660-fefd-4751-96e9-54a54870d36b",
                         EnableTransactionGroup = false,
                         EnableTransactionReverseGroup = false,
                         CountTransactionGroup = 0,
                         ReverseGroupConfig = 0,
                    }
                },
                ModuleEndPoints = new List<ModuleEndPoint>
                {
                    new ModuleEndPoint
                    {
                        Id = 13297,
                        Url = "http://10.20.11.112:8080/FCB/httpUsecaseRunner"
                    }
                }
            };
            dbContext.Modules.Add(module);
            dbContext.SaveChanges();
            return dbContext;
        }

    }
}
