using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Reflection;
using Xunit;
using Xunit.Sdk;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared
{

    public class RequestmanagerOptionsFixture
    {
        public RequestmanagerOptionsFixture()
        {
            SystemSettings.RequestManagerOptions = new RequestManagerOptionsBuilder().Build();
        }
    }

    //[CollectionDefinition("RequestmanagerOptions collection")]
    //public class RequestmanagerOptionsCollection : ICollectionFixture<RequestmanagerOptionsFixture>
    //{
    //    // This class has no code, and is never created. Its purpose is simply
    //    // to be the place to apply [CollectionDefinition] and all the
    //    // ICollectionFixture<> interfaces.
    //}
}
