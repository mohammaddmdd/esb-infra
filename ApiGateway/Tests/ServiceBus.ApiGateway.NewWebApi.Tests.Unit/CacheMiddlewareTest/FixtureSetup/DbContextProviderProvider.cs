using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.CacheMiddlewareTest.FixtureSetup
{
    internal class DbContextProviderProvider
    {
        internal static BaseContext CreateAndSetup()
        {
            var dbContext = InMemoryDbContextProvider.createMock();
            var requestCache = new List<RequestCache>
            {
                new RequestCache
                    {
                        Id = Guid.NewGuid(),
                        RequestId = Guid.NewGuid().ToString(),
                        CacheKey = "Cache:CacheId(5e4aa660-fefd-4751-96e9-54a54870d36b):customernumber-10007",
                        ContentType = "application/json",
                        ExpireDateTime = DateTime.Now.AddHours(2), //Convert.ToDateTime("2022-02-23 13:30:09.493"),
                        HttpStatusCode = 200,
                        IsClientCache = false,
                        ModuleApiId = 25579,
                        ResponsHeader = "{\"Content - Encoding\":[]}",
                        RequestBody = "{\"CustomerNumber\": \"10007\"}",
                        ResponseBody = "{\"rsCode\": 0,\"isSuccess\": true,\"message\": \"عمليات با موفقيت انجام شد\"}",
                        CreatedAt = Convert.ToDateTime("2022-02-01 12:30:09.530")
                    },
                 new RequestCache
                    {
                        Id = Guid.NewGuid(),
                        RequestId = Guid.NewGuid().ToString(),
                        CacheKey = "Cache:Client(5245):Test1992",
                        ContentType = "application/json",
                        ExpireDateTime = DateTime.Now.AddHours(2), //Convert.ToDateTime("2022-02-23 13:30:09.493"),
                        HttpStatusCode = 200,
                        IsClientCache = false,
                        ModuleApiId = 25579,
                        ResponsHeader = "{\"Content - Encoding\":[]}",
                        RequestBody = "{\"CustomerNumber\": \"10007\"}",
                        ResponseBody = "{\"rsCode\": 0,\"isSuccess\": true,\"message\": \"عمليات با موفقيت انجام شد\"}",
                        CreatedAt = Convert.ToDateTime("2022-02-01 12:30:09.530")
                    }
             };
            dbContext.RequestCaches.AddRange(requestCache);
            dbContext.SaveChanges();
            return dbContext;
        }

    }
}
