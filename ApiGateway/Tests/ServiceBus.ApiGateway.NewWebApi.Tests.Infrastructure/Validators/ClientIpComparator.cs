using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators
{
    public static class ClientIpComparator
    {
        //public static bool IsEqual(this ClientIp actual, ClientIp expected)
        //{
        //    return actual.Id == expected.Id &&
        //            actual.ClientId == expected.ClientId &&
        //            actual.IpAddress == expected.IpAddress;
        //}

        public static bool IsEqual(this List<ClientIp> actual, List<ClientIp> expected)
        {
            if (actual.Count != expected.Count) return false;

            foreach (var expectedItem in expected)
                if (!CanFindMatchItem(actual, expectedItem))
                    return false;

            return true;

        }

        private static bool CanFindMatchItem(List<ClientIp> actual, ClientIp expectedItem)
        {
            var MatchItems = actual.Select(expectedItem =>
                                                expectedItem.IpAddress == expectedItem.IpAddress &&
                                                expectedItem.ClientId == expectedItem.ClientId &&
                                                expectedItem.Id == expectedItem.Id);
            
            if (MatchItems.Count() == 0) return false;

            return true;

        }
    }
}
