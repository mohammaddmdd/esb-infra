using FakeItEasy;
using StackExchange.Redis;
using System;
using System.Net;

namespace Infrastructures.RedisConnectionPools.Tests.Unit.FixtureSetup
{
    internal class MockServerCounters : ServerCounters
    {
        public MockServerCounters()
            : base(A.Fake<EndPoint>()) { }

        public new long TotalOutstanding => new Random().Next(0, 150);
    }
}