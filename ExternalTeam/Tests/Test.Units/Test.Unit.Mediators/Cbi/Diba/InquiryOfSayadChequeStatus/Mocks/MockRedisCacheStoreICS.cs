using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Mocks
{
    public class MockRedisCacheStoreICS : Infrastructure.MockBackendCacheService
    {              
        public new Task<T> GetKey<T>(string key) where T : class
        {
            return Task.FromResult<T>(null);
        }             
    }
}