using System.Linq;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators
{
    public class ResponseComparator
    {
        public static bool IsEqual(Response actual, Response expected)
        {
            if (actual == null && expected == null)
                return true;

            if (actual == null || expected == null)
                return false;

            if (actual.StatusCode == expected.StatusCode &&
                actual.ContentType == expected.ContentType &&
                actual.ContentLength == expected.ContentLength &&
                actual.Headers.Except(expected.Headers).Count() == 0 &&
                expected.Headers.Except(actual.Headers).Count() == 0 )
                return true;

            return false;
        }
    }
}
